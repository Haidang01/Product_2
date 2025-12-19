import React from 'react'
import { Box, Button } from '@mui/material'
import SearchOutlinedIcon from '@mui/icons-material/SearchOutlined'
import { useForm, FieldValues } from 'react-hook-form'
import { useTranslation } from 'react-i18next'
import { HdsField } from '../../ui/Modal/HdsManualDialog'
import { HdsFormAutocompleteField, HdsFormInputField } from '../../ui/Form'

type ManualSearchSectionProps = {
  fields: HdsField[]
  search: (data: Record<string, unknown>) => void
}

const ManualSearchSection: React.FC<ManualSearchSectionProps> = ({
  fields,
  search,
}) => {
  const { t } = useTranslation()
  const form = useForm<FieldValues, unknown, undefined>()
  const onSubmit = () => search(form.getValues())

  return (
    <form onSubmit={form.handleSubmit(onSubmit)}>
      <Box
        sx={{
          display: 'flex',
          flexWrap: 'wrap',
          gap: 2,
          width: '100%',
          alignItems: 'center',
        }}
      >
        {fields.map(field => (
          <Box key={field.property} sx={{ width: field.width }}>
            {field.type === 'autocomplete' ? (
              <HdsFormAutocompleteField field={field} form={form} />
            ) : (
              <HdsFormInputField field={field} form={form} />
            )}
          </Box>
        ))}
        <Button
          startIcon={<SearchOutlinedIcon />}
          variant='contained'
          color='primary'
          type='submit'
          size='small'
        >
          {t('button.search')}
        </Button>
      </Box>
    </form>
  )
}

export default ManualSearchSection
