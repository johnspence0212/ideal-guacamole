<script setup lang="ts">
import { onMounted, ref } from 'vue'
import { Effect } from 'effect'
import { workoutTemplateApi } from '@/api/workoutTemplateApi'
import type {
  CreateWorkoutTemplateInput,
  WorkoutTemplate,
  WorkoutTemplateExerciseInput,
  WorkoutTemplateListItem
} from '@/api/types/schema'
import { Button } from '@/components/ui/button'
import { Input } from '@/components/ui/input'

const templates = ref<WorkoutTemplateListItem[]>([])
const loading = ref(false)
const saving = ref(false)
const error = ref<string | null>(null)
const editingId = ref<number | null>(null)
const name = ref('')
const description = ref('')
const notes = ref('')
const exercises = ref<WorkoutTemplateExerciseInput[]>([
  { name: '', targetSets: 3, targetReps: 10, targetWeight: null, restSeconds: null, notes: null, sortOrder: 0 }
])

async function loadTemplates() {
  loading.value = true
  error.value = null
  try {
    templates.value = [...(await Effect.runPromise(workoutTemplateApi.getAll()))]
  } catch {
    error.value = 'Failed to load templates'
  } finally {
    loading.value = false
  }
}

function resetForm() {
  editingId.value = null
  name.value = ''
  description.value = ''
  notes.value = ''
  exercises.value = [
    { name: '', targetSets: 3, targetReps: 10, targetWeight: null, restSeconds: null, notes: null, sortOrder: 0 }
  ]
}

function addExerciseRow() {
  exercises.value.push({
    name: '',
    targetSets: 3,
    targetReps: 10,
    targetWeight: null,
    restSeconds: null,
    notes: null,
    sortOrder: exercises.value.length
  })
}

function removeExerciseRow(index: number) {
  exercises.value.splice(index, 1)
  exercises.value.forEach((e, i) => {
    e.sortOrder = i
  })
}

function moveExercise(index: number, direction: -1 | 1) {
  const target = index + direction
  if (target < 0 || target >= exercises.value.length) return
  const current = exercises.value[index]
  const swap = exercises.value[target]
  if (!current || !swap) return
  exercises.value[index] = swap
  exercises.value[target] = current
  exercises.value.forEach((e, i) => {
    e.sortOrder = i
  })
}

function buildPayload(): CreateWorkoutTemplateInput | null {
  const trimmedName = name.value.trim()
  const validExercises = exercises.value
    .filter((e) => e.name.trim())
    .map((e, index) => ({
      name: e.name.trim(),
      targetSets: e.targetSets,
      targetReps: e.targetReps,
      targetWeight: e.targetWeight ?? null,
      restSeconds: e.restSeconds ?? null,
      notes: e.notes?.trim() || null,
      sortOrder: index
    }))

  if (!trimmedName || validExercises.length === 0) return null

  return {
    name: trimmedName,
    description: description.value.trim() || null,
    notes: notes.value.trim() || null,
    exercises: validExercises
  }
}

async function saveTemplate() {
  const payload = buildPayload()
  if (!payload) {
    error.value = 'Name and at least one exercise are required'
    return
  }

  saving.value = true
  error.value = null
  try {
    if (editingId.value) {
      await Effect.runPromise(workoutTemplateApi.update(editingId.value, payload))
    } else {
      await Effect.runPromise(workoutTemplateApi.create(payload))
    }
    resetForm()
    await loadTemplates()
  } catch {
    error.value = editingId.value ? 'Failed to update template' : 'Failed to create template'
  } finally {
    saving.value = false
  }
}

async function editTemplate(id: number) {
  error.value = null
  try {
    const template: WorkoutTemplate = await Effect.runPromise(workoutTemplateApi.getById(id))
    editingId.value = template.id
    name.value = template.name
    description.value = template.description ?? ''
    notes.value = template.notes ?? ''
    exercises.value = template.exercises.map((e) => ({
      name: e.name,
      targetSets: e.targetSets,
      targetReps: e.targetReps,
      targetWeight: e.targetWeight,
      restSeconds: e.restSeconds,
      notes: e.notes,
      sortOrder: e.sortOrder
    }))
  } catch {
    error.value = 'Failed to load template'
  }
}

async function deleteTemplate(id: number) {
  try {
    await Effect.runPromise(workoutTemplateApi.delete(id))
    if (editingId.value === id) resetForm()
    await loadTemplates()
  } catch {
    error.value = 'Failed to delete template'
  }
}

onMounted(() => {
  loadTemplates()
})
</script>

<template>
  <div class="flex flex-1 flex-col gap-6 p-4">
    <div>
      <h1 class="text-2xl font-semibold">Templates</h1>
      <p class="text-sm text-muted-foreground">
        Reusable workout days with exercise goals
      </p>
    </div>

    <form class="space-y-4 rounded-md border p-4" @submit.prevent="saveTemplate">
      <h2 class="font-medium">{{ editingId ? 'Edit template' : 'New template' }}</h2>
      <Input v-model="name" placeholder="Template name (e.g. Push Day)" class="max-w-md" />
      <Input v-model="description" placeholder="Description (optional)" class="max-w-md" />
      <Input v-model="notes" placeholder="Notes (optional)" class="max-w-md" />

      <div class="space-y-2">
        <div
          v-for="(exercise, index) in exercises"
          :key="index"
          class="flex flex-wrap items-end gap-2 rounded-md border p-3"
        >
          <div class="min-w-[140px] flex-1">
            <label class="text-xs text-muted-foreground">Exercise</label>
            <Input v-model="exercise.name" placeholder="Bench Press" />
          </div>
          <div class="w-20">
            <label class="text-xs text-muted-foreground">Sets</label>
            <Input v-model.number="exercise.targetSets" type="number" min="1" />
          </div>
          <div class="w-20">
            <label class="text-xs text-muted-foreground">Reps</label>
            <Input v-model.number="exercise.targetReps" type="number" min="1" />
          </div>
          <div class="w-24">
            <label class="text-xs text-muted-foreground">Weight</label>
            <Input
              :model-value="exercise.targetWeight ?? undefined"
              type="number"
              min="0"
              step="0.5"
              @update:model-value="(v) => (exercise.targetWeight = v === '' || v === undefined ? null : Number(v))"
            />
          </div>
          <div class="w-24">
            <label class="text-xs text-muted-foreground">Rest (s)</label>
            <Input
              :model-value="exercise.restSeconds ?? undefined"
              type="number"
              min="0"
              @update:model-value="(v) => (exercise.restSeconds = v === '' || v === undefined ? null : Number(v))"
            />
          </div>
          <div class="flex gap-1">
            <Button type="button" variant="outline" size="sm" @click="moveExercise(index, -1)">
              Up
            </Button>
            <Button type="button" variant="outline" size="sm" @click="moveExercise(index, 1)">
              Down
            </Button>
            <Button
              v-if="exercises.length > 1"
              type="button"
              variant="ghost"
              size="sm"
              @click="removeExerciseRow(index)"
            >
              Remove
            </Button>
          </div>
        </div>
      </div>

      <div class="flex gap-2">
        <Button type="button" variant="outline" @click="addExerciseRow">Add exercise</Button>
        <Button type="submit" :disabled="saving">
          {{ editingId ? 'Update template' : 'Save template' }}
        </Button>
        <Button v-if="editingId" type="button" variant="ghost" @click="resetForm">Cancel</Button>
      </div>
    </form>

    <p v-if="error" class="text-sm text-destructive">{{ error }}</p>
    <p v-if="loading" class="text-sm text-muted-foreground">Loading…</p>

    <div v-else class="space-y-3">
      <h2 class="font-medium">Saved templates</h2>
      <div v-for="template in templates" :key="template.id" class="space-y-1 rounded-md border p-4">
        <div class="flex items-start justify-between gap-2">
          <div>
            <h3 class="font-medium">{{ template.name }}</h3>
            <p v-if="template.description" class="text-sm text-muted-foreground">
              {{ template.description }}
            </p>
            <p class="text-sm text-muted-foreground">
              {{ template.exerciseCount }} exercise{{ template.exerciseCount === 1 ? '' : 's' }}
            </p>
          </div>
          <div class="flex shrink-0 gap-2">
            <Button size="sm" variant="outline" @click="editTemplate(template.id)">Edit</Button>
            <Button size="sm" variant="ghost" @click="deleteTemplate(template.id)">Delete</Button>
          </div>
        </div>
      </div>
      <p v-if="templates.length === 0" class="text-sm text-muted-foreground">
        No templates yet. Create one above.
      </p>
    </div>
  </div>
</template>
