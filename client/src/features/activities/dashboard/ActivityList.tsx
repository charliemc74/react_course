import { Box } from "@mui/material";
import ActivityCard from "./ActivityCard";
import type { Activity } from "../../../lib/types/activity";

type Props = {
    activitiesList: Activity[]
    selectActivity: (id: string) => void
}

export default function ActivityList({activitiesList, selectActivity}: Props) {
  return (
    <Box sx={{display: 'flex', flexDirection: 'column', gap: 3}}>
        {activitiesList.map(activity => (
            <ActivityCard key={activity.id} activity={activity} selectActivity={selectActivity} />
        ))}
    </Box>
  )
}
