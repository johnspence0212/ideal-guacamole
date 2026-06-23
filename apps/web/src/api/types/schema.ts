import { Schema } from 'effect'

export const BaseEntitySchema = Schema.Struct({
  id: Schema.Number,
  createdAt: Schema.DateFromString,
  updatedAt: Schema.optional(Schema.DateFromString)
})

export const TaskSchema = Schema.Struct({
  id: Schema.Number,
  createdAt: Schema.DateFromString,
  updatedAt: Schema.optional(Schema.DateFromString),
  title: Schema.String,
  description: Schema.optional(Schema.String),
  isCompleted: Schema.Boolean
})

export type Task = Schema.Schema.Type<typeof TaskSchema>

export const WorkoutStatus = {
  Active: 0,
  Completed: 1,
  Abandoned: 2
} as const

export type WorkoutStatusValue = (typeof WorkoutStatus)[keyof typeof WorkoutStatus]

export const WorkoutTemplateExerciseSchema = Schema.Struct({
  id: Schema.Number,
  name: Schema.String,
  targetSets: Schema.Number,
  targetReps: Schema.Number,
  targetWeight: Schema.optional(Schema.NullOr(Schema.Number)),
  restSeconds: Schema.optional(Schema.NullOr(Schema.Number)),
  notes: Schema.optional(Schema.NullOr(Schema.String)),
  sortOrder: Schema.Number
})

export type WorkoutTemplateExercise = Schema.Schema.Type<typeof WorkoutTemplateExerciseSchema>

export const WorkoutTemplateSchema = Schema.Struct({
  id: Schema.Number,
  name: Schema.String,
  description: Schema.optional(Schema.NullOr(Schema.String)),
  notes: Schema.optional(Schema.NullOr(Schema.String)),
  createdAt: Schema.DateFromString,
  updatedAt: Schema.optional(Schema.DateFromString),
  exercises: Schema.Array(WorkoutTemplateExerciseSchema)
})

export type WorkoutTemplate = Schema.Schema.Type<typeof WorkoutTemplateSchema>

export const WorkoutTemplateListItemSchema = Schema.Struct({
  id: Schema.Number,
  name: Schema.String,
  description: Schema.optional(Schema.NullOr(Schema.String)),
  exerciseCount: Schema.Number,
  createdAt: Schema.DateFromString
})

export type WorkoutTemplateListItem = Schema.Schema.Type<typeof WorkoutTemplateListItemSchema>

export const WorkoutPlanTemplateSummarySchema = Schema.Struct({
  templateId: Schema.Number,
  templateName: Schema.String,
  sortOrder: Schema.Number
})

export type WorkoutPlanTemplateSummary = Schema.Schema.Type<typeof WorkoutPlanTemplateSummarySchema>

export const WorkoutPlanSchema = Schema.Struct({
  id: Schema.Number,
  name: Schema.String,
  description: Schema.optional(Schema.NullOr(Schema.String)),
  notes: Schema.optional(Schema.NullOr(Schema.String)),
  goalWorkoutsPerWeek: Schema.Number,
  durationWeeks: Schema.Number,
  startDate: Schema.optional(Schema.NullOr(Schema.String)),
  createdAt: Schema.DateFromString,
  updatedAt: Schema.optional(Schema.DateFromString),
  templates: Schema.Array(WorkoutPlanTemplateSummarySchema)
})

export type WorkoutPlan = Schema.Schema.Type<typeof WorkoutPlanSchema>

export const WorkoutPlanListItemSchema = Schema.Struct({
  id: Schema.Number,
  name: Schema.String,
  goalWorkoutsPerWeek: Schema.Number,
  durationWeeks: Schema.Number,
  startDate: Schema.optional(Schema.NullOr(Schema.String)),
  templateCount: Schema.Number
})

export type WorkoutPlanListItem = Schema.Schema.Type<typeof WorkoutPlanListItemSchema>

export const WorkoutSessionExerciseSchema = Schema.Struct({
  id: Schema.Number,
  exerciseName: Schema.String,
  targetSets: Schema.Number,
  targetReps: Schema.Number,
  targetWeight: Schema.optional(Schema.NullOr(Schema.Number)),
  actualSets: Schema.Number,
  actualReps: Schema.Number,
  actualWeight: Schema.optional(Schema.NullOr(Schema.Number)),
  goalHit: Schema.Boolean,
  completed: Schema.Boolean,
  notes: Schema.optional(Schema.NullOr(Schema.String)),
  sortOrder: Schema.Number
})

export type WorkoutSessionExercise = Schema.Schema.Type<typeof WorkoutSessionExerciseSchema>

export const WorkoutSessionSchema = Schema.Struct({
  id: Schema.Number,
  workoutPlanId: Schema.Number,
  planName: Schema.String,
  workoutTemplateId: Schema.Number,
  templateName: Schema.String,
  status: Schema.Number,
  startedAt: Schema.DateFromString,
  completedAt: Schema.optional(Schema.NullOr(Schema.DateFromString)),
  durationSeconds: Schema.optional(Schema.NullOr(Schema.Number)),
  notes: Schema.optional(Schema.NullOr(Schema.String)),
  createdAt: Schema.DateFromString,
  updatedAt: Schema.optional(Schema.DateFromString),
  exercises: Schema.Array(WorkoutSessionExerciseSchema)
})

export type WorkoutSession = Schema.Schema.Type<typeof WorkoutSessionSchema>

export interface WorkoutTemplateExerciseInput {
  name: string
  targetSets: number
  targetReps: number
  targetWeight?: number | null
  restSeconds?: number | null
  notes?: string | null
  sortOrder: number
}

export interface CreateWorkoutTemplateInput {
  name: string
  description?: string | null
  notes?: string | null
  exercises: WorkoutTemplateExerciseInput[]
}

export interface WorkoutPlanTemplateAssignment {
  templateId: number
  sortOrder: number
}

export interface CreateWorkoutPlanInput {
  name: string
  description?: string | null
  notes?: string | null
  goalWorkoutsPerWeek: number
  durationWeeks: number
  startDate?: string | null
  templates: WorkoutPlanTemplateAssignment[]
}

export interface WorkoutSessionExerciseUpdate {
  id: number
  actualSets: number
  actualReps: number
  actualWeight?: number | null
  completed: boolean
  notes?: string | null
}

export interface UpdateWorkoutSessionInput {
  notes?: string | null
  exercises: WorkoutSessionExerciseUpdate[]
}

export const AuthResponseSchema = Schema.Struct({
  accessToken: Schema.String,
  expiresAt: Schema.DateFromString
})

export const UserSchema = Schema.Struct({
  id: Schema.Number,
  email: Schema.String,
  displayName: Schema.optional(Schema.NullOr(Schema.String))
})
