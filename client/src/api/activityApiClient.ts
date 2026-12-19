import apiClient from './apiClient'
import type { Activity, CreateActivity, EditActivity } from '../lib/types/activity'

// The calls for the activities endpoints. Each returns just the data,
// so components never deal with axios responses.
export const activityApiClient = {
  list: () =>
    apiClient.get<Activity[]>('/activities').then(response => response.data),

  details: (id: string) =>
    apiClient.get<Activity>(`/activities/${id}`).then(response => response.data),

  // The API answers with the new activity's id.
  create: (activity: CreateActivity) =>
    apiClient.post<string>('/activities', activity).then(response => response.data),

  update: (activity: EditActivity) =>
    apiClient.put<void>(`/activities/${activity.id}`, activity).then(() => undefined),

  delete: (id: string) =>
    apiClient.delete<void>(`/activities/${id}`).then(() => undefined),
}
