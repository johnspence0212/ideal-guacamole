<script setup lang="ts">
import { RouterLink } from 'vue-router'
</script>

<template>
  <div class="flex flex-1 flex-col gap-6 p-4">
    <div>
      <h1 class="text-3xl font-bold">Workout Tracker</h1>
      <p class="mt-2 text-muted-foreground">
        Store plans, run sessions, and log completed workouts.
      </p>
    </div>

    <div class="grid gap-4 sm:grid-cols-3">
      <RouterLink
        to="/plans"
        class="rounded-md border p-4 transition-colors hover:bg-muted/50"
      >
        <h2 class="font-semibold">Plans</h2>
        <p class="mt-1 text-sm text-muted-foreground">
          Create workout plans, assign templates, and start sessions.
        </p>
      </RouterLink>
      <RouterLink
        to="/templates"
        class="rounded-md border p-4 transition-colors hover:bg-muted/50"
      >
        <h2 class="font-semibold">Templates</h2>
        <p class="mt-1 text-sm text-muted-foreground">
          Build reusable workout days with exercise goals.
        </p>
      </RouterLink>
      <RouterLink
        to="/history"
        class="rounded-md border p-4 transition-colors hover:bg-muted/50"
      >
        <h2 class="font-semibold">History</h2>
        <p class="mt-1 text-sm text-muted-foreground">
          Review completed workouts on the calendar and in detail cards.
        </p>
      </RouterLink>
    </div>
  </div>
</template>
