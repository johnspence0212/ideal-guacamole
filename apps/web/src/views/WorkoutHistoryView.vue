<script setup lang="ts">
import { computed, onMounted, ref } from 'vue'
import { Effect } from 'effect'
import { workoutSessionApi } from '@/api/workoutSessionApi'
import type { WorkoutSession } from '@/api/types/schema'
import WorkoutHistoryCalendar from '@/components/workout/WorkoutHistoryCalendar.vue'

const sessions = ref<WorkoutSession[]>([])
const loading = ref(false)
const error = ref<string | null>(null)
const selectedDate = ref<Date | undefined>(undefined)

const lastTen = computed(() => sessions.value.slice(0, 10))

const filteredSessions = computed(() => {
  if (!selectedDate.value) return sessions.value
  return sessions.value.filter((session) => {
    if (!session.completedAt) return false
    const completed = new Date(session.completedAt)
    return (
      completed.getFullYear() === selectedDate.value!.getFullYear() &&
      completed.getMonth() === selectedDate.value!.getMonth() &&
      completed.getDate() === selectedDate.value!.getDate()
    )
  })
})

function formatDate(date: Date | null | undefined): string {
  if (!date) return 'Unknown date'
  return date.toLocaleDateString(undefined, {
    weekday: 'short',
    month: 'short',
    day: 'numeric',
    hour: 'numeric',
    minute: '2-digit'
  })
}

function formatDuration(seconds: number | null | undefined): string {
  if (!seconds) return '—'
  const minutes = Math.floor(seconds / 60)
  const secs = seconds % 60
  return `${minutes}m ${secs}s`
}

function sessionGoalSummary(session: WorkoutSession): string {
  const hit = session.exercises.filter((e) => e.goalHit).length
  return `${hit}/${session.exercises.length} goals hit`
}

async function loadHistory() {
  loading.value = true
  error.value = null
  try {
    const result = await Effect.runPromise(workoutSessionApi.getCompleted())
    sessions.value = [...result]
  } catch {
    error.value = 'Failed to load workout history'
  } finally {
    loading.value = false
  }
}

onMounted(() => {
  loadHistory()
})
</script>

<template>
  <div class="flex flex-1 flex-col gap-6 p-4">
    <div>
      <h1 class="text-2xl font-semibold">History</h1>
      <p class="text-sm text-muted-foreground">Completed workouts only — no scheduled sessions</p>
    </div>

    <p v-if="error" class="text-sm text-destructive">{{ error }}</p>
    <p v-if="loading" class="text-sm text-muted-foreground">Loading…</p>

    <template v-else>
      <WorkoutHistoryCalendar v-model="selectedDate" :sessions="sessions" />

      <section class="space-y-3">
        <h2 class="font-medium">Last 10 completed workouts</h2>
        <div v-if="lastTen.length === 0" class="text-sm text-muted-foreground">
          No completed workouts yet. Start one from your plans.
        </div>
        <ul v-else class="space-y-2 text-sm">
          <li
            v-for="session in lastTen"
            :key="session.id"
            class="flex justify-between gap-2 rounded-md border px-3 py-2"
          >
            <span>{{ session.templateName }} · {{ session.planName }}</span>
            <span class="text-muted-foreground shrink-0">{{ formatDate(session.completedAt) }}</span>
          </li>
        </ul>
      </section>

      <section class="space-y-3">
        <div class="flex items-center justify-between gap-2">
          <h2 class="font-medium">
            {{ selectedDate ? 'Workouts on selected date' : 'All completed workouts' }}
          </h2>
          <button
            v-if="selectedDate"
            type="button"
            class="text-sm text-muted-foreground underline"
            @click="selectedDate = undefined"
          >
            Clear filter
          </button>
        </div>

        <div
          v-for="session in filteredSessions"
          :key="session.id"
          class="space-y-3 rounded-md border p-4"
        >
          <div class="flex items-start justify-between gap-2">
            <div>
              <h3 class="font-medium">{{ session.templateName }}</h3>
              <p class="text-sm text-muted-foreground">{{ session.planName }}</p>
            </div>
            <div class="text-right text-sm text-muted-foreground">
              <p>{{ formatDate(session.completedAt) }}</p>
              <p>{{ formatDuration(session.durationSeconds) }}</p>
            </div>
          </div>

          <p class="text-sm">
            <span
              class="rounded-full px-2 py-0.5 text-xs font-medium"
              :class="
                session.exercises.every((e) => e.goalHit)
                  ? 'bg-emerald-100 text-emerald-800 dark:bg-emerald-950 dark:text-emerald-200'
                  : 'bg-amber-100 text-amber-800 dark:bg-amber-950 dark:text-amber-200'
              "
            >
              {{ sessionGoalSummary(session) }}
            </span>
          </p>

          <div class="space-y-2">
            <div
              v-for="exercise in session.exercises"
              :key="exercise.id"
              class="rounded-md bg-muted/40 px-3 py-2 text-sm"
            >
              <div class="flex items-center justify-between gap-2">
                <span class="font-medium">{{ exercise.exerciseName }}</span>
                <span
                  class="text-xs"
                  :class="exercise.goalHit ? 'text-emerald-600' : 'text-amber-600'"
                >
                  {{ exercise.goalHit ? 'Goal hit' : 'Goal missed' }}
                </span>
              </div>
              <p class="text-muted-foreground">
                Target: {{ exercise.targetSets }}×{{ exercise.targetReps }}
                <span v-if="exercise.targetWeight"> @ {{ exercise.targetWeight }}</span>
              </p>
              <p>
                Actual: {{ exercise.actualSets }}×{{ exercise.actualReps }}
                <span v-if="exercise.actualWeight"> @ {{ exercise.actualWeight }}</span>
              </p>
            </div>
          </div>

          <p v-if="session.notes" class="text-sm text-muted-foreground">{{ session.notes }}</p>
        </div>

        <p v-if="filteredSessions.length === 0" class="text-sm text-muted-foreground">
          No workouts for this selection.
        </p>
      </section>
    </template>
  </div>
</template>
