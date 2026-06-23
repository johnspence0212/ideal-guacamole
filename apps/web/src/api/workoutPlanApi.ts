import { Effect, Schema } from 'effect'
import { ParseError } from 'effect/ParseResult'
import { ApiError, httpClient } from './base/client'
import {
  WorkoutPlanListItemSchema,
  WorkoutPlanSchema,
  type CreateWorkoutPlanInput,
  type WorkoutPlan,
  type WorkoutPlanListItem
} from './types/schema'

class WorkoutPlanApi {
  getAll(): Effect.Effect<readonly WorkoutPlanListItem[], ApiError | ParseError> {
    return httpClient.get<unknown>('/workoutplan').pipe(
      Effect.flatMap(Schema.decodeUnknown(Schema.Array(WorkoutPlanListItemSchema)))
    )
  }

  getById(id: number): Effect.Effect<WorkoutPlan, ApiError | ParseError> {
    return httpClient.get<unknown>(`/workoutplan/${id}`).pipe(
      Effect.flatMap(Schema.decodeUnknown(WorkoutPlanSchema))
    )
  }

  create(input: CreateWorkoutPlanInput): Effect.Effect<WorkoutPlan, ApiError | ParseError> {
    return httpClient.post<unknown>('/workoutplan', input).pipe(
      Effect.flatMap(Schema.decodeUnknown(WorkoutPlanSchema))
    )
  }

  update(id: number, input: CreateWorkoutPlanInput): Effect.Effect<WorkoutPlan, ApiError | ParseError> {
    return httpClient.put<unknown, CreateWorkoutPlanInput>(`/workoutplan/${id}`, input).pipe(
      Effect.flatMap(Schema.decodeUnknown(WorkoutPlanSchema))
    )
  }

  delete(id: number) {
    return httpClient.delete(`/workoutplan/${id}`)
  }
}

export const workoutPlanApi = new WorkoutPlanApi()
