import { Card } from '@mui/material';
import { ReactNode } from 'react';
import ButtonGroupSearch, { ButtonGroupItem } from './ButtonGroupSearch';

type Props = {
  searchSection: ReactNode;
  buttonGroup: ButtonGroupItem[];
};

const SearchArea = (props: Props) => {
  return (
    <Card variant="outlined" sx={{ padding: 3 }}>
      {props.searchSection}
      <ButtonGroupSearch buttons={props.buttonGroup} />
    </Card>
  );
};

export default SearchArea;
