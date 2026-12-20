import { Paper, Typography, Box, TextField, Button } from '@mui/material'

type Props = {
  closeForm: () => void
}

export default function ActivityForm({ closeForm }: Props) {
  return (
    <Paper sx={{borderRadius: 3, padding: 3}}>
        <Typography variant="h5" gutterBottom color="primary">
            Create activity
        </Typography>
        <Box component='form' sx={{ display: 'flex', flexDirection: 'column', gap: 3 }}>
            <TextField label='Title' />
            <TextField label='Description' multiline rows={3} />
            <TextField label='Category' />
            <TextField label='Date' type="datetime-local" slotProps={{ inputLabel: { shrink: true } }} />
            <TextField label='City' />
            <TextField label='Venue' />
            <Box sx={{ display: 'flex', justifyContent: 'end', gap: 3 }}>
                <Button onClick={closeForm} color='inherit'>Cancel</Button>
                <Button color='success' variant="contained">Submit</Button>
            </Box>
        </Box>
    </Paper>
  )
}
