import { Effect, Schema } from 'effect'
import { ParseError } from 'effect/ParseResult'
import { ApiError, httpClient } from './base/client'
import {
  WorkoutSessionSchema,
  type UpdateWorkoutSessionInput,
  type WorkoutSession
} from './types/schema'

class WorkoutSessionApi {
  start(planId: number, templateId: number): Effect.Effect<WorkoutSession, ApiError | ParseError> {
    return httpClient.post<unknown>('/workoutsession/start', { planId, templateId }).pipe(
      Effect.flatMap(Schema.decodeUnknown(WorkoutSessionSchema))
    )
  }

  getById(id: number): Effect.Effect<WorkoutSession, ApiError | ParseError> {
    return httpClient.get<unknown>(`/workoutsession/${id}`).pipe(
      Effect.flatMap(Schema.decodeUnknown(WorkoutSessionSchema))
    )
  }

  getActive(): Effect.Effect<WorkoutSession, ApiError | ParseError> {
    return httpClient.get<unknown>('/workoutsession/active').pipe(
      Effect.flatMap(Schema.decodeUnknown(WorkoutSessionSchema))
    )
  }

  getCompleted(): Effect.Effect<readonly WorkoutSession[], ApiError | ParseError> {
    return httpClient.get<unknown>('/workoutsession/completed').pipe(
      Effect.flatMap(Schema.decodeUnknown(Schema.Array(WorkoutSessionSchema)))
    )
  }

  update(id: number, input: UpdateWorkoutSessionInput): Effect.Effect<WorkoutSession, ApiError | ParseError> {
    return httpClient.put<unknown, UpdateWorkoutSessionInput>(`/workoutsession/${id}`, input).pipe(
      Effect.flatMap(Schema.decodeUnknown(WorkoutSessionSchema))
    )
  }

  complete(
    id: number,
    input: { durationSeconds?: number | null; notes?: string | null }
  ): Effect.Effect<WorkoutSession, ApiError | ParseError> {
    return httpClient
      .post<unknown>(`/workoutsession/${id}/complete`, input)
      .pipe(Effect.flatMap(Schema.decodeUnknown(WorkoutSessionSchema)))
  }

  abandon(id: number): Effect.Effect<WorkoutSession, ApiError | ParseError> {
    return httpClient.post<unknown>(`/workoutsession/${id}/abandon`, {}).pipe(
      Effect.flatMap(Schema.decodeUnknown(WorkoutSessionSchema))
    )
  }
}

export const workoutSessionApi = new WorkoutSessionApi()
