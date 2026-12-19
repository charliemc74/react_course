// Matches Domain/Activity.cs. Property names are camelCase because ASP.NET sends JSON that way.
export type Activity = {
  id: string
  title: string
  date: string // JSON has no date type, so DateTime arrives as text
  description: string
  category: string
  isCancelled: boolean
  city: string
  venue: string
  latitude: number | null // double? in C#
  longitude: number | null
}

// Matches CreateActivityDTO: no id (the server creates it) and no isCancelled.
export type CreateActivity = Omit<Activity, 'id' | 'isCancelled'>

// Matches EditActivityDTO: the same shape as Activity.
export type EditActivity = Activity
