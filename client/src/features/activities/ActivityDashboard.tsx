import { Grid } from '@mui/material'
import type { Activity } from '../../lib/types/activity'

type Props = {
  activitiesList: Activity[]
}

export default function ActivityDashboard({activitiesList}: Props) {
  return (
    <Grid container>
        <Grid size={9}>
            <ul>
              {
                activitiesList.map((activity) => (
                <li key={activity.id}>
                  <strong>{activity.title}</strong> <small>({activity.id})</small>
                </li>
                ))
              }
            </ul>
        </Grid>
    </Grid>
  )
}
