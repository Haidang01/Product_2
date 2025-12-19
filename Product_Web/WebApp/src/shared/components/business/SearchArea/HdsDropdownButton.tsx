import React, { useState, useRef } from 'react';
import {
  Button,
  ButtonGroup,
  ClickAwayListener,
  Grow,
  Paper,
  Popper,
  MenuList,
  MenuItem,
  Tooltip,
} from '@mui/material';
import ArrowDropDownIcon from '@mui/icons-material/ArrowDropDown';

/**
 * Represents a single option in the dropdown menu.
 * It includes the label, click handler, optional disable state, optional icon, and optional tooltip text.
 */
export interface HdsDropdownOption {
  /**
   * The label text displayed for the dropdown option.
   */
  label: string;

  /**
   * The function to be called when the option is clicked.
   */
  onClick: () => void;

  /**
   * Indicates whether the option is disabled and unclickable.
   * This is an optional property and defaults to `false` if not provided.
   */
  disabled?: boolean;

  /**
   * An optional icon displayed next to the option label.
   */
  icon?: React.ReactNode;

  /**
   * Optional tooltip text that appears when hovering over the option.
   */
  tooltip?: string;
}

/**
 * Props for the dropdown button component.
 * It includes the options to be displayed in the dropdown, the button label, and the icon shown at the start of the button.
 */
export interface IHdsDropdownButton {
  /**
   * An array of options to be displayed in the dropdown.
   */
  options: HdsDropdownOption[];

  /**
   * The label displayed on the dropdown button.
   */
  buttonLabel: string;

  /**
   * The icon displayed at the start of the dropdown button.
   */
  startIcon: React.ReactNode;

  /**
   * Indicates whether the dropdown button is hidden.
   * This is an optional property and defaults to `false` if not provided.
   * If set to `true`, the dropdown button will not be rendered.
   */
  hidden?: boolean;
}

const HdsDropdownButton: React.FC<IHdsDropdownButton> = ({ options, startIcon, buttonLabel }) => {
  // State to control whether the dropdown menu is open or closed
  const [open, setOpen] = useState(false);

  // Reference to the button element, used to anchor the dropdown menu
  const anchorRef = useRef<HTMLDivElement>(null);

  // Toggles the visibility of the dropdown menu
  const handleToggle = () => {
    setOpen((prevOpen) => !prevOpen);
  };

  // Closes the dropdown menu when a click happens outside of the button
  const handleClose = (event: Event | React.SyntheticEvent) => {
    if (!anchorRef.current?.contains(event.target as HTMLElement)) return;
    setOpen(false);
  };

  return (
    <>
      <ButtonGroup variant="contained" ref={anchorRef}>
        <Button
          size="small"
          onClick={handleToggle}
          startIcon={startIcon}
          endIcon={<ArrowDropDownIcon />}
          aria-controls={open ? 'dropdown-menu' : undefined}
          aria-expanded={open ? 'true' : undefined}
          aria-haspopup="menu"
        >
          {buttonLabel}
        </Button>
      </ButtonGroup>
      <Popper open={open} anchorEl={anchorRef.current} role={undefined} transition disablePortal sx={{ zIndex: 5 }}>
        {({ TransitionProps }) => (
          <Grow
            {...TransitionProps}
            style={{
              transformOrigin: 'center top',
            }}
          >
            <Paper>
              <ClickAwayListener onClickAway={handleClose}>
                <MenuList>
                  {options.map((option, index) => (
                    <MenuItem
                      key={index}
                      onClick={() => {
                        option.onClick();
                        setOpen(false);
                      }}
                      disabled={option.disabled}
                    >
                      {option.icon && <>{option.icon}&nbsp;</>}
                      {option.tooltip ? (
                        <Tooltip title={option.tooltip}>
                          <span>{option.label}</span>
                        </Tooltip>
                      ) : (
                        option.label
                      )}
                    </MenuItem>
                  ))}
                </MenuList>
              </ClickAwayListener>
            </Paper>
          </Grow>
        )}
      </Popper>
    </>
  );
};

export default HdsDropdownButton;
