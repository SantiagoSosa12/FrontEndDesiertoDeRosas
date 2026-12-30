import { Typography } from "@mui/material"
import Services from "./catalog/Services"

export const Home = () => {
  return (
    <div style={{ backgroundColor: 'black' }}>
      <Typography variant='h1'>
        Desierto de Rosas.
      </Typography>
      <Typography variant="subtitle1" sx={{ fontSize: 49 }}>
        AGRUPACIÓN MUSICAL.
      </Typography>
      <Services />
    </div>
  )
}
