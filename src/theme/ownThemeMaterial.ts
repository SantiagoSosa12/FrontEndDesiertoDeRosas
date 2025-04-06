import { createTheme } from '@mui/material/styles'

const theme = createTheme({
  typography: {
    // Fuente por defecto para todo lo que no se sobreescriba (parrafos)
    fontFamily: 'Poppins, sans-serif',
    h1: {
        fontFamily: 'Gagalin, sans-serif',
    },
    h2: {
        fontFamily: 'Gagalin, sans-serif'
    },
    subtitle1: { 
        fontFamily: 'Glacial Indifference' 
    },
  },
  // Puedes añadir más personalizaciones aquí si quieres
})

export default theme
