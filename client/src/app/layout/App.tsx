import { useEffect, useState } from "react"
import type { Activity } from "../../lib/types/activity"
import { Container, CssBaseline } from "@mui/material";
import { activityApiClient } from "../../api/activityApiClient";
import NavBar from "./NavBar";
import ActivityDashboard from "../../features/activities/ActivityDashboard";

function App() {

  const [activities, setActivities] = useState<Activity[]>([]);

  useEffect(() => {
    activityApiClient.list()
      .then(setActivities)
      .catch(error => console.error(error));
  }, [])

  return (
    <>
      <CssBaseline/>
      <NavBar />
      <Container maxWidth="xl" sx={{ mt: 3 }}>
        <ActivityDashboard activitiesList={activities} />
      </Container>
            
    </>
  )
}

export default App
