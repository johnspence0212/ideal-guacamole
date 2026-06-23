<script setup lang="ts">
import { computed, ref, watch } from 'vue'
import type { WorkoutSession } from '@/api/types/schema'
import { Button } from '@/components/ui/button'

const props = defineProps<{
  sessions: WorkoutSession[]
  modelValue?: Date
}>()

const emit = defineEmits<{
  'update:modelValue': [value: Date | undefined]
}>()

const viewMonth = ref(new Date())

const monthLabel = computed(() =>
  viewMonth.value.toLocaleDateString(undefined, { month: 'long', year: 'numeric' })
)

const daysInMonth = computed(() => {
  const year = viewMonth.value.getFullYear()
  const month = viewMonth.value.getMonth()
  const firstDay = new Date(year, month, 1)
  const lastDay = new Date(year, month + 1, 0)
  const startPad = (firstDay.getDay() + 6) % 7
  const days: Array<{ date: Date; inMonth: boolean }> = []

  for (let i = 0; i < startPad; i++) {
    const d = new Date(year, month, 1 - (startPad - i))
    days.push({ date: d, inMonth: false })
  }

  for (let day = 1; day <= lastDay.getDate(); day++) {
    days.push({ date: new Date(year, month, day), inMonth: true })
  }

  while (days.length % 7 !== 0) {
    const next = days.length - startPad - lastDay.getDate() + 1
    days.push({ date: new Date(year, month + 1, next), inMonth: false })
  }

  return days
})

const completedDates = computed(() => {
  const set = new Set<string>()
  for (const session of props.sessions) {
    if (!session.completedAt) continue
    const d = new Date(session.completedAt)
    set.add(`${d.getFullYear()}-${d.getMonth()}-${d.getDate()}`)
  }
  return set
})

function dateKey(date: Date): string {
  return `${date.getFullYear()}-${date.getMonth()}-${date.getDate()}`
}

function isSameDay(a: Date | undefined, b: Date): boolean {
  if (!a) return false
  return a.getFullYear() === b.getFullYear() && a.getMonth() === b.getMonth() && a.getDate() === b.getDate()
}

function hasWorkout(date: Date): boolean {
  return completedDates.value.has(dateKey(date))
}

function selectDate(date: Date) {
  if (!hasWorkout(date)) return
  emit('update:modelValue', date)
}

function prevMonth() {
  viewMonth.value = new Date(viewMonth.value.getFullYear(), viewMonth.value.getMonth() - 1, 1)
}

function nextMonth() {
  viewMonth.value = new Date(viewMonth.value.getFullYear(), viewMonth.value.getMonth() + 1, 1)
}

watch(
  () => props.modelValue,
  (value) => {
    if (value) {
      viewMonth.value = new Date(value.getFullYear(), value.getMonth(), 1)
    }
  }
)
</script>

<template>
  <div class="rounded-md border p-4">
    <div class="mb-4 flex items-center justify-between">
      <h2 class="font-medium">{{ monthLabel }}</h2>
      <div class="flex gap-1">
        <Button type="button" variant="outline" size="sm" @click="prevMonth">Prev</Button>
        <Button type="button" variant="outline" size="sm" @click="nextMonth">Next</Button>
      </div>
    </div>

    <div class="mb-2 grid grid-cols-7 gap-1 text-center text-xs text-muted-foreground">
      <span v-for="label in ['Mon', 'Tue', 'Wed', 'Thu', 'Fri', 'Sat', 'Sun']" :key="label">
        {{ label }}
      </span>
    </div>

    <div class="grid grid-cols-7 gap-1">
      <button
        v-for="(day, index) in daysInMonth"
        :key="index"
        type="button"
        class="relative flex h-10 items-center justify-center rounded-md text-sm transition-colors"
        :class="{
          'text-muted-foreground/50': !day.inMonth,
          'bg-primary text-primary-foreground': isSameDay(modelValue, day.date),
          'hover:bg-muted': day.inMonth && hasWorkout(day.date) && !isSameDay(modelValue, day.date),
          'cursor-default opacity-60': day.inMonth && !hasWorkout(day.date)
        }"
        :disabled="!hasWorkout(day.date)"
        @click="selectDate(day.date)"
      >
        {{ day.date.getDate() }}
        <span
          v-if="hasWorkout(day.date)"
          class="absolute bottom-1 size-1.5 rounded-full bg-emerald-500"
          :class="{ 'bg-primary-foreground': isSameDay(modelValue, day.date) }"
        />
      </button>
    </div>
  </div>
</template>
