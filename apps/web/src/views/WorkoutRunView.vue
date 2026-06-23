<script setup lang="ts">
import { computed, onMounted, onUnmounted, ref, watch } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { Effect } from 'effect'
import { workoutSessionApi } from '@/api/workoutSessionApi'
import type { WorkoutSession } from '@/api/types/schema'
import { WorkoutStatus } from '@/api/types/schema'
import { Button } from '@/components/ui/button'
import { Input } from '@/components/ui/input'

interface EditableExercise {
  id: number
  exerciseName: string
  targetSets: number
  targetReps: number
  targetWeight: number | null | undefined
  actualSets: number
  actualReps: number
  actualWeight: number | null | undefined
  goalHit: boolean
  completed: boolean
  notes: string | null | undefined
  sortOrder: number
}

const route = useRoute()
const router = useRouter()
const session = ref<WorkoutSession | null>(null)
const exercises = ref<EditableExercise[]>([])
const notes = ref('')
const loading = ref(false)
const saving = ref(false)
const error = ref<string | null>(null)
const elapsedSeconds = ref(0)
let timerHandle: ReturnType<typeof setInterval> | null = null

const sessionId = computed(() => Number(route.params.id))

function formatElapsed(totalSeconds: number): string {
  const hours = Math.floor(totalSeconds / 3600)
  const minutes = Math.floor((totalSeconds % 3600) / 60)
  const seconds = totalSeconds % 60
  if (hours > 0) {
    return `${hours}:${String(minutes).padStart(2, '0')}:${String(seconds).padStart(2, '0')}`
  }
  return `${minutes}:${String(seconds).padStart(2, '0')}`
}

function startTimer() {
  stopTimer()
  if (!session.value) return
  const update = () => {
    elapsedSeconds.value = Math.max(
      0,
      Math.floor((Date.now() - new Date(session.value!.startedAt).getTime()) / 1000)
    )
  }
  update()
  timerHandle = setInterval(update, 1000)
}

function stopTimer() {
  if (timerHandle) {
    clearInterval(timerHandle)
    timerHandle = null
  }
}

async function loadSession() {
  loading.value = true
  error.value = null
  try {
    const result = await Effect.runPromise(workoutSessionApi.getById(sessionId.value))
    if (result.status !== WorkoutStatus.Active) {
      error.value = 'This workout session is no longer active'
      session.value = result
      exercises.value = result.exercises.map((e) => ({
        id: e.id,
        exerciseName: e.exerciseName,
        targetSets: e.targetSets,
        targetReps: e.targetReps,
        targetWeight: e.targetWeight,
        actualSets: e.actualSets,
        actualReps: e.actualReps,
        actualWeight: e.actualWeight,
        goalHit: e.goalHit,
        completed: e.completed,
        notes: e.notes,
        sortOrder: e.sortOrder
      }))
      notes.value = result.notes ?? ''
      stopTimer()
      return
    }
    session.value = result
    exercises.value = result.exercises.map((e) => ({
      id: e.id,
      exerciseName: e.exerciseName,
      targetSets: e.targetSets,
      targetReps: e.targetReps,
      targetWeight: e.targetWeight,
      actualSets: e.actualSets,
      actualReps: e.actualReps,
      actualWeight: e.actualWeight,
      goalHit: e.goalHit,
      completed: e.completed,
      notes: e.notes,
      sortOrder: e.sortOrder
    }))
    notes.value = result.notes ?? ''
    startTimer()
  } catch {
    error.value = 'Failed to load workout session'
  } finally {
    loading.value = false
  }
}

function buildUpdatePayload() {
  return {
    notes: notes.value.trim() || null,
    exercises: exercises.value.map((e) => ({
      id: e.id,
      actualSets: e.actualSets,
      actualReps: e.actualReps,
      actualWeight: e.actualWeight ?? null,
      completed: e.completed,
      notes: e.notes?.trim() || null
    }))
  }
}

async function saveProgress() {
  if (!session.value) return
  saving.value = true
  error.value = null
  try {
    const updated = await Effect.runPromise(
      workoutSessionApi.update(session.value.id, buildUpdatePayload())
    )
    session.value = updated
    exercises.value = updated.exercises.map((e) => ({
      id: e.id,
      exerciseName: e.exerciseName,
      targetSets: e.targetSets,
      targetReps: e.targetReps,
      targetWeight: e.targetWeight,
      actualSets: e.actualSets,
      actualReps: e.actualReps,
      actualWeight: e.actualWeight,
      goalHit: e.goalHit,
      completed: e.completed,
      notes: e.notes,
      sortOrder: e.sortOrder
    }))
  } catch {
    error.value = 'Failed to save progress'
  } finally {
    saving.value = false
  }
}

async function finishWorkout() {
  if (!session.value) return
  saving.value = true
  error.value = null
  try {
    await Effect.runPromise(workoutSessionApi.update(session.value.id, buildUpdatePayload()))
    await Effect.runPromise(
      workoutSessionApi.complete(session.value.id, {
        durationSeconds: elapsedSeconds.value,
        notes: notes.value.trim() || null
      })
    )
    stopTimer()
    await router.push({ name: 'history' })
  } catch {
    error.value = 'Failed to finish workout'
  } finally {
    saving.value = false
  }
}

watch(sessionId, () => {
  loadSession()
})

onMounted(() => {
  loadSession()
})

onUnmounted(() => {
  stopTimer()
})
</script>

<template>
  <div class="flex flex-1 flex-col gap-6 p-4">
    <div class="flex items-start justify-between gap-4">
      <div>
        <h1 class="text-2xl font-semibold">{{ session?.templateName ?? 'Workout' }}</h1>
        <p class="text-sm text-muted-foreground">
          {{ session?.planName ?? 'Plan' }} · Elapsed {{ formatElapsed(elapsedSeconds) }}
        </p>
      </div>
      <div class="flex gap-2">
        <Button
          variant="outline"
          :disabled="saving || loading || session?.status !== WorkoutStatus.Active"
          @click="saveProgress"
        >
          Save
        </Button>
        <Button
          :disabled="saving || loading || session?.status !== WorkoutStatus.Active"
          @click="finishWorkout"
        >
          Finish workout
        </Button>
      </div>
    </div>

    <p v-if="error" class="text-sm text-destructive">{{ error }}</p>
    <p v-if="loading" class="text-sm text-muted-foreground">Loading…</p>

    <div v-else class="space-y-6">
      <section
        v-for="exercise in exercises"
        :key="exercise.id"
        class="space-y-3 rounded-md border p-4"
      >
        <div>
          <h2 class="font-medium">{{ exercise.exerciseName }}</h2>
          <p class="text-sm text-muted-foreground">
            Goal: {{ exercise.targetSets }}×{{ exercise.targetReps }}
            <span v-if="exercise.targetWeight"> @ {{ exercise.targetWeight }}</span>
          </p>
        </div>
        <div class="flex flex-wrap items-end gap-3">
          <div class="w-20">
            <label class="text-xs text-muted-foreground">Actual sets</label>
            <Input v-model.number="exercise.actualSets" type="number" min="0" />
          </div>
          <div class="w-20">
            <label class="text-xs text-muted-foreground">Actual reps</label>
            <Input v-model.number="exercise.actualReps" type="number" min="0" />
          </div>
          <div class="w-24">
            <label class="text-xs text-muted-foreground">Actual weight</label>
            <Input
              :model-value="exercise.actualWeight ?? undefined"
              type="number"
              min="0"
              step="0.5"
              @update:model-value="(v) => (exercise.actualWeight = v === '' || v === undefined ? null : Number(v))"
            />
          </div>
          <label class="flex items-center gap-2 pb-2 text-sm">
            <input v-model="exercise.completed" type="checkbox" class="size-4 rounded border" />
            Completed
          </label>
        </div>
      </section>

      <div class="space-y-2">
        <label class="text-sm font-medium">Notes</label>
        <Input v-model="notes" placeholder="Optional workout notes" />
      </div>
    </div>
  </div>
</template>
