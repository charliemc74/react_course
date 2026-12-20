import { Grid } from '@mui/material'
import type { Activity } from '../../../lib/types/activity'
import ActivityList from './ActivityList'
import ActivityDetail from '../detail/ActivityDetail'
import ActivityForm from '../form/ActivityForm'

type Props = {
  activitiesList: Activity[]
  selectedActivity?: Activity
  selectActivity: (id: string) => void
  cancelSelectActivity: () => void
  editMode: boolean
  closeForm: () => void
}

export default function ActivityDashboard({activitiesList, selectedActivity, selectActivity, cancelSelectActivity, editMode, closeForm}: Props) {
  return (
    <Grid container spacing={3}>
        <Grid size={7}>
            <ActivityList activitiesList={activitiesList} selectActivity={selectActivity} />
        </Grid>
        <Grid size={5}>
            {/* Right-hand side: the form, or the selected activity, or nothing */}
            {editMode && <ActivityForm closeForm={closeForm} />}
            {selectedActivity && !editMode && <ActivityDetail activity={selectedActivity} cancelSelectActivity={cancelSelectActivity} />}
        </Grid>
    </Grid>
  )
}
