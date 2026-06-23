import { Effect, Schema } from 'effect'
import { ParseError } from 'effect/ParseResult'
import { ApiError, httpClient } from './base/client'
import {
  WorkoutTemplateListItemSchema,
  WorkoutTemplateSchema,
  type CreateWorkoutTemplateInput,
  type WorkoutTemplate,
  type WorkoutTemplateListItem
} from './types/schema'

class WorkoutTemplateApi {
  getAll(): Effect.Effect<readonly WorkoutTemplateListItem[], ApiError | ParseError> {
    return httpClient.get<unknown>('/workouttemplate').pipe(
      Effect.flatMap(Schema.decodeUnknown(Schema.Array(WorkoutTemplateListItemSchema)))
    )
  }

  getById(id: number): Effect.Effect<WorkoutTemplate, ApiError | ParseError> {
    return httpClient.get<unknown>(`/workouttemplate/${id}`).pipe(
      Effect.flatMap(Schema.decodeUnknown(WorkoutTemplateSchema))
    )
  }

  create(input: CreateWorkoutTemplateInput): Effect.Effect<WorkoutTemplate, ApiError | ParseError> {
    return httpClient.post<unknown>('/workouttemplate', input).pipe(
      Effect.flatMap(Schema.decodeUnknown(WorkoutTemplateSchema))
    )
  }

  update(id: number, input: CreateWorkoutTemplateInput): Effect.Effect<WorkoutTemplate, ApiError | ParseError> {
    return httpClient.put<unknown, CreateWorkoutTemplateInput>(`/workouttemplate/${id}`, input).pipe(
      Effect.flatMap(Schema.decodeUnknown(WorkoutTemplateSchema))
    )
  }

  delete(id: number) {
    return httpClient.delete(`/workouttemplate/${id}`)
  }
}

export const workoutTemplateApi = new WorkoutTemplateApi()
