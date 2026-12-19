import { useEffect, useState } from "react"
import type { Activity } from "./lib/types/activity"
import { Typography } from "@mui/material";
import axios from "axios";

function App() {

  const [activities, setActivities] = useState<Activity[]>([]);

  useEffect(() => {
    axios.get<Activity[]>('https://localhost:5001/api/activities')
         .then(response => setActivities(response.data))
         .catch(error => console.error(error));
  }, [])

  return (
    <>
      <Typography variant="h3">Reactivities</Typography>
      <ul>
        { 
          activities.map((activity) => (
          <li key={activity.id}>
            <strong>{activity.title}</strong> <small>({activity.id})</small>
          </li>
          ))
        }
      </ul>
    </>
  )
}

export default App
