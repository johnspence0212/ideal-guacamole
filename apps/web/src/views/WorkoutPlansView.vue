<script setup lang="ts">
import { computed, onMounted, ref } from 'vue'
import { useRouter } from 'vue-router'
import { Effect } from 'effect'
import { workoutPlanApi } from '@/api/workoutPlanApi'
import { workoutTemplateApi } from '@/api/workoutTemplateApi'
import { workoutSessionApi } from '@/api/workoutSessionApi'
import type {
  CreateWorkoutPlanInput,
  WorkoutPlan,
  WorkoutPlanListItem,
  WorkoutPlanTemplateAssignment,
  WorkoutSession,
  WorkoutTemplateListItem
} from '@/api/types/schema'
import { WorkoutStatus } from '@/api/types/schema'
import { Button } from '@/components/ui/button'
import { Input } from '@/components/ui/input'

const router = useRouter()
const plans = ref<WorkoutPlanListItem[]>([])
const availableTemplates = ref<WorkoutTemplateListItem[]>([])
const completedSessions = ref<WorkoutSession[]>([])
const loading = ref(false)
const saving = ref(false)
const error = ref<string | null>(null)
const editingId = ref<number | null>(null)
const startPlanId = ref<number | null>(null)

const name = ref('')
const description = ref('')
const notes = ref('')
const goalWorkoutsPerWeek = ref(3)
const durationWeeks = ref(12)
const startDate = ref('')
const selectedTemplateIds = ref<number[]>([])

const planDetails = ref<Map<number, WorkoutPlan>>(new Map())

async function loadData() {
  loading.value = true
  error.value = null
  try {
    const [planList, templateList, sessions] = await Promise.all([
      Effect.runPromise(workoutPlanApi.getAll()),
      Effect.runPromise(workoutTemplateApi.getAll()),
      Effect.runPromise(workoutSessionApi.getCompleted())
    ])
    plans.value = [...planList]
    availableTemplates.value = [...templateList]
    completedSessions.value = [...sessions]
  } catch {
    error.value = 'Failed to load plans'
  } finally {
    loading.value = false
  }
}

function resetForm() {
  editingId.value = null
  name.value = ''
  description.value = ''
  notes.value = ''
  goalWorkoutsPerWeek.value = 3
  durationWeeks.value = 12
  startDate.value = ''
  selectedTemplateIds.value = []
}

function toggleTemplate(templateId: number) {
  if (selectedTemplateIds.value.includes(templateId)) {
    selectedTemplateIds.value = selectedTemplateIds.value.filter((id) => id !== templateId)
  } else {
    selectedTemplateIds.value = [...selectedTemplateIds.value, templateId]
  }
}

function buildPayload(): CreateWorkoutPlanInput | null {
  const trimmedName = name.value.trim()
  if (!trimmedName || selectedTemplateIds.value.length === 0) return null

  const templates: WorkoutPlanTemplateAssignment[] = selectedTemplateIds.value.map(
    (templateId, index) => ({
      templateId,
      sortOrder: index
    })
  )

  return {
    name: trimmedName,
    description: description.value.trim() || null,
    notes: notes.value.trim() || null,
    goalWorkoutsPerWeek: goalWorkoutsPerWeek.value,
    durationWeeks: durationWeeks.value,
    startDate: startDate.value || null,
    templates
  }
}

async function savePlan() {
  const payload = buildPayload()
  if (!payload) {
    error.value = 'Name and at least one template are required'
    return
  }

  saving.value = true
  error.value = null
  try {
    if (editingId.value) {
      await Effect.runPromise(workoutPlanApi.update(editingId.value, payload))
    } else {
      await Effect.runPromise(workoutPlanApi.create(payload))
    }
    resetForm()
    await loadData()
  } catch {
    error.value = editingId.value ? 'Failed to update plan' : 'Failed to create plan'
  } finally {
    saving.value = false
  }
}

async function editPlan(id: number) {
  error.value = null
  try {
    const plan = await Effect.runPromise(workoutPlanApi.getById(id))
    planDetails.value.set(id, plan)
    editingId.value = plan.id
    name.value = plan.name
    description.value = plan.description ?? ''
    notes.value = plan.notes ?? ''
    goalWorkoutsPerWeek.value = plan.goalWorkoutsPerWeek
    durationWeeks.value = plan.durationWeeks
    startDate.value = plan.startDate ?? ''
    selectedTemplateIds.value = plan.templates.map((t) => t.templateId)
  } catch {
    error.value = 'Failed to load plan'
  }
}

async function deletePlan(id: number) {
  try {
    await Effect.runPromise(workoutPlanApi.delete(id))
    if (editingId.value === id) resetForm()
    await loadData()
  } catch {
    error.value = 'Failed to delete plan'
  }
}

async function ensurePlanDetail(planId: number): Promise<WorkoutPlan | null> {
  if (planDetails.value.has(planId)) {
    return planDetails.value.get(planId) ?? null
  }
  try {
    const plan = await Effect.runPromise(workoutPlanApi.getById(planId))
    planDetails.value.set(planId, plan)
    return plan
  } catch {
    return null
  }
}

function openStartDialog(planId: number) {
  startPlanId.value = planId
}

function closeStartDialog() {
  startPlanId.value = null
}

const startPlan = computed(() =>
  startPlanId.value ? planDetails.value.get(startPlanId.value) : undefined
)

async function openStartDialogWithPlan(planId: number) {
  await ensurePlanDetail(planId)
  openStartDialog(planId)
}

async function startWorkout(templateId: number) {
  if (!startPlanId.value) return
  error.value = null
  try {
    const session = await Effect.runPromise(
      workoutSessionApi.start(startPlanId.value, templateId)
    )
    closeStartDialog()
    await router.push({ name: 'workout-run', params: { id: session.id } })
  } catch {
    error.value = 'Failed to start workout'
  }
}

function getWeekStart(date: Date): Date {
  const d = new Date(date)
  const day = d.getDay()
  const diff = day === 0 ? -6 : 1 - day
  d.setDate(d.getDate() + diff)
  d.setHours(0, 0, 0, 0)
  return d
}

function planProgress(plan: WorkoutPlanListItem) {
  const sessions = completedSessions.value.filter(
    (s) => s.workoutPlanId === plan.id && s.status === WorkoutStatus.Completed
  )
  const now = new Date()
  const weekStart = getWeekStart(now)
  const workoutsThisWeek = sessions.filter((s) => {
    if (!s.completedAt) return false
    return new Date(s.completedAt) >= weekStart
  }).length

  let currentWeek: number | null = null
  let consistency: number | null = null

  if (plan.startDate) {
    const start = new Date(plan.startDate)
    const daysElapsed = Math.max(0, Math.floor((now.getTime() - start.getTime()) / 86400000))
    const weeksElapsed = Math.max(1, Math.ceil((daysElapsed + 1) / 7))
    currentWeek = Math.min(plan.durationWeeks, Math.floor(daysElapsed / 7) + 1)
    const expected = weeksElapsed * plan.goalWorkoutsPerWeek
    consistency = expected > 0 ? Math.round((sessions.length / expected) * 100) : null
  }

  return {
    workoutsThisWeek,
    totalCompleted: sessions.length,
    currentWeek,
    consistency
  }
}

onMounted(() => {
  loadData()
})
</script>

<template>
  <div class="flex flex-1 flex-col gap-6 p-4">
    <div>
      <h1 class="text-2xl font-semibold">Plans</h1>
      <p class="text-sm text-muted-foreground">
        Group templates into plans and track progress from completed workouts
      </p>
    </div>

    <form class="space-y-4 rounded-md border p-4" @submit.prevent="savePlan">
      <h2 class="font-medium">{{ editingId ? 'Edit plan' : 'New plan' }}</h2>
      <Input v-model="name" placeholder="Plan name" class="max-w-md" />
      <Input v-model="description" placeholder="Description (optional)" class="max-w-md" />
      <Input v-model="notes" placeholder="Notes (optional)" class="max-w-md" />
      <div class="flex flex-wrap gap-4">
        <div class="w-40">
          <label class="text-xs text-muted-foreground">Goal workouts / week</label>
          <Input v-model.number="goalWorkoutsPerWeek" type="number" min="1" />
        </div>
        <div class="w-40">
          <label class="text-xs text-muted-foreground">Duration (weeks)</label>
          <Input v-model.number="durationWeeks" type="number" min="1" />
        </div>
        <div class="w-44">
          <label class="text-xs text-muted-foreground">Start date (optional)</label>
          <Input v-model="startDate" type="date" />
        </div>
      </div>

      <div>
        <p class="mb-2 text-sm font-medium">Templates</p>
        <div v-if="availableTemplates.length === 0" class="text-sm text-muted-foreground">
          Create templates first, then assign them here.
        </div>
        <div v-else class="flex flex-wrap gap-2">
          <Button
            v-for="template in availableTemplates"
            :key="template.id"
            type="button"
            size="sm"
            :variant="selectedTemplateIds.includes(template.id) ? 'default' : 'outline'"
            @click="toggleTemplate(template.id)"
          >
            {{ template.name }}
          </Button>
        </div>
      </div>

      <div class="flex gap-2">
        <Button type="submit" :disabled="saving">
          {{ editingId ? 'Update plan' : 'Save plan' }}
        </Button>
        <Button v-if="editingId" type="button" variant="ghost" @click="resetForm">Cancel</Button>
      </div>
    </form>

    <p v-if="error" class="text-sm text-destructive">{{ error }}</p>
    <p v-if="loading" class="text-sm text-muted-foreground">Loading…</p>

    <div v-else class="space-y-3">
      <h2 class="font-medium">Saved plans</h2>
      <div v-for="plan in plans" :key="plan.id" class="space-y-2 rounded-md border p-4">
        <div class="flex items-start justify-between gap-2">
          <div>
            <h3 class="font-medium">{{ plan.name }}</h3>
            <p class="text-sm text-muted-foreground">
              {{ plan.templateCount }} template{{ plan.templateCount === 1 ? '' : 's' }} ·
              {{ plan.goalWorkoutsPerWeek }}/week · {{ plan.durationWeeks }} weeks
            </p>
            <p class="mt-1 text-sm text-muted-foreground">
              This week: {{ planProgress(plan).workoutsThisWeek }} /
              {{ plan.goalWorkoutsPerWeek }} · Total completed:
              {{ planProgress(plan).totalCompleted }}
              <span v-if="planProgress(plan).currentWeek">
                · Week {{ planProgress(plan).currentWeek }} of {{ plan.durationWeeks }}
              </span>
              <span v-if="planProgress(plan).consistency !== null">
                · Consistency: {{ planProgress(plan).consistency }}%
              </span>
            </p>
          </div>
          <div class="flex shrink-0 gap-2">
            <Button size="sm" @click="openStartDialogWithPlan(plan.id)">Start workout</Button>
            <Button size="sm" variant="outline" @click="editPlan(plan.id)">Edit</Button>
            <Button size="sm" variant="ghost" @click="deletePlan(plan.id)">Delete</Button>
          </div>
        </div>
      </div>
      <p v-if="plans.length === 0" class="text-sm text-muted-foreground">
        No plans yet. Create one above.
      </p>
    </div>

    <div
      v-if="startPlanId && startPlan"
      class="fixed inset-0 z-50 flex items-center justify-center bg-black/40 p-4"
      @click.self="closeStartDialog"
    >
      <div class="w-full max-w-md space-y-4 rounded-md border bg-background p-4 shadow-lg">
        <h2 class="font-semibold">Start workout — {{ startPlan.name }}</h2>
        <p class="text-sm text-muted-foreground">Choose a template from this plan</p>
        <div class="flex flex-col gap-2">
          <Button
            v-for="template in startPlan.templates"
            :key="template.templateId"
            variant="outline"
            class="justify-start"
            @click="startWorkout(template.templateId)"
          >
            {{ template.templateName }}
          </Button>
        </div>
        <Button variant="ghost" @click="closeStartDialog">Cancel</Button>
      </div>
    </div>
  </div>
</template>
