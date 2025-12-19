import React from 'react'
import { Button, ButtonProps, Stack } from '@mui/material'
import HdsDropdownButton, { IHdsDropdownButton } from './HdsDropdownButton'

export type ButtonGroupItem = ButtonProps | IHdsDropdownButton

interface ButtonGroupProps {
  buttons: ButtonGroupItem[]
}

const ButtonGroupSearch: React.FC<ButtonGroupProps> = ({ buttons }) => {
  return (
    <Stack direction='row' sx={{ flexWrap: 'wrap', marginTop: 2, gap: 1 }}>
      {buttons.map(
        (button, index) =>
          !button.hidden &&
          ('options' in button ? (
            <HdsDropdownButton
              key={button.buttonLabel || index}
              buttonLabel={button.buttonLabel}
              startIcon={button.startIcon}
              options={button.options}
            />
          ) : (
            <Button
              key={button.key || index}
              {...button}
              variant='contained'
              size='small'
            >
              {button.children}
            </Button>
          ))
      )}
    </Stack>
  )
}

export default ButtonGroupSearch
