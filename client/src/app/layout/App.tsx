import { useEffect, useState } from "react"
import type { Activity } from "../../lib/types/activity"
import { Box, Container, CssBaseline } from "@mui/material";
import { activityApiClient } from "../../api/activityApiClient";
import NavBar from "./NavBar";
import ActivityDashboard from "../../features/activities/dashboard/ActivityDashboard";

function App() {

  const [activities, setActivities] = useState<Activity[]>([]);
  const [selectedActivity, setSelectedActivity] = useState<Activity | undefined>(undefined);
  const [editMode, setEditMode] = useState(false);

  // View: show the detail panel, and close the form if it was open.
  const handleSelectActivity = (id: string) => {
    setSelectedActivity(activities.find(a => a.id === id));
    setEditMode(false);
  };

  const handleCancelSelectActivity = () => {
    setSelectedActivity(undefined);
  };

  // Create Activity: show the form, and clear any selected activity.
  const handleOpenForm = () => {
    setSelectedActivity(undefined);
    setEditMode(true);
  };

  const handleCloseForm = () => {
    setEditMode(false);
  };

  useEffect(() => {
    activityApiClient.list()
      .then(setActivities)
      .catch(error => console.error(error));
  }, [])

  return (
    <Box sx={{ bgcolor: '#EEEEEE' }}>
      <CssBaseline/>  
      <NavBar openForm={handleOpenForm} />
      <Container maxWidth="xl" sx={{ mt: 3 }}>
        <ActivityDashboard
          activitiesList={activities}
          selectedActivity={selectedActivity}
          selectActivity={handleSelectActivity}
          cancelSelectActivity={handleCancelSelectActivity}
          editMode={editMode}
          closeForm={handleCloseForm}
        />
      </Container>            
    </Box>
  )
}

export default App
