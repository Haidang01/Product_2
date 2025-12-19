import {
  Grid2 as Grid,
  IconButton,
  Typography,
  Divider,
  Button,
  Stack,
  Switch,
  FormControlLabel,
} from '@mui/material'
import React, { useState, useEffect } from 'react'
import { Controller, useForm } from 'react-hook-form'
import { useTranslation } from 'react-i18next'
import { MdDelete } from 'react-icons/md'
import AddOutlinedIcon from '@mui/icons-material/AddOutlined'
import { SearchOutlined } from '@mui/icons-material'
import { AutocompleteOption } from '@/shared/types'
import _ from 'lodash'
import { generateUuidV4 } from '@/shared/utils'
import { BootstrapTooltip } from '..'
import { HdsFormAutocompleteField, HdsFormInputField } from '../Form'
import HdsDialogWrapper from '../HdsDialogWrapper'
import { MuiTableColumn } from '@/shared/types'

type HdsAdvancedSearchModalProps = {
  isOpen?: boolean
  listItem?: MuiTableColumn[]
  onClose: () => void
  setSearchCriteria: React.Dispatch<React.SetStateAction<Record<string, any>>>}

const HdsAdvancedSearchModal: React.FC<HdsAdvancedSearchModalProps> = ({
  isOpen,
  listItem = [],
  onClose,
  setSearchCriteria,
}) => {
  const form = useForm()
  const { t } = useTranslation()
  const defaultRow = {
    itemCode: '',
    itemValue: '',
    negation: '',
    comparison: 'Equal',
    id: generateUuidV4(),
    type: 'text',
  }
  const comparisonOptions: AutocompleteOption[] = [
    { value: 'Equal', label: t('comparison_options.equal') },
    { value: 'StartWith', label: t('comparison_options.start_with') },
    { value: 'EndWith', label: t('comparison_options.end_with') },
    { value: 'Like', label: t('comparison_options.like') },
    {
      value: 'GreaterOrEqual',
      label: t('comparison_options.greater_or_equal'),
    },
    { value: 'Greater', label: t('comparison_options.greater') },
    { value: 'LessOrEqual', label: t('comparison_options.less_or_equal') },
    { value: 'Less', label: t('comparison_options.less') },
  ]

  const [dataSource, setDataSource] = useState<Record<string, unknown>[]>([
    defaultRow,
  ])

  useEffect(() => {
    if (isOpen) {
      form.reset()
      setDataSource([defaultRow])
    }
  }, [isOpen])

  const addNewRow = () => {
    const newRow = {
      itemCode: '',
      itemValue: '',
      negation: '',
      comparison: 'Equal',
      id: generateUuidV4(),
    }
    setDataSource(prev => [...prev, newRow])
  }

  const removeRow = (id: number) => {
    setDataSource(prev => {
      const updatedData = prev.filter(row => row.id !== id)
      const rowIndex = prev.findIndex(row => row.id === id)
      form.unregister([
        `ItemCode${rowIndex + 1}`,
        `ItemValue${rowIndex + 1}`,
        `Negation${rowIndex + 1}`,
        `Comparison${rowIndex + 1}`,
      ])
      return updatedData
    })
  }

  const removeEmptyProperties = (
    obj: Record<string, unknown>
  ): Record<string, unknown> => {
    return Object.fromEntries(
      Object.entries(obj).filter(([, value]) => value !== '' && value !== null)
    )
  }

  const onSubmit = () => {
    const data = form.getValues()
    const cleanedData = removeEmptyProperties(data)
    setSearchCriteria(cleanedData)
    onClose()
  }

  return (
    <HdsDialogWrapper
      open={isOpen}
      titleChildren={
        <Stack direction={'row'} spacing={2}>
          <Typography variant='h5'>
            {t('search_advance_modal.title')}
          </Typography>
          <FormControlLabel
            control={<Switch size='small' />}
            label='AND/OR'
            labelPlacement='start'
          />
        </Stack>
      }
      onClose={onClose}
      onOk={onSubmit}
      okText={t('button.search')}
      maxWidth='md'
      okButtonProps={{
        startIcon: <SearchOutlined />,
      }}
    >
      <form onSubmit={form.handleSubmit(onSubmit)}>
        <Grid container spacing={2} sx={{ textAlign: 'center' }}>
          {[
            t('search_advance_modal.item'),
            t('search_advance_modal.value'),
            t('search_advance_modal.negation'),
            t('search_advance_modal.comparison'),
            '#',
          ].map((header, index) => (
            <Grid key={index} size={[3, 3, 2, 3, 1][index]}>
              <Typography variant='subtitle1'>{header}</Typography>
            </Grid>
          ))}
        </Grid>
        <Divider sx={{ my: 1 }} />
        {dataSource.map((row, index) => (
          <Grid
            container
            spacing={2}
            key={row.id as string}
            sx={{ height: '50px', alignContent: 'center' }}
          >
            <Grid size={3}>
              <HdsFormAutocompleteField
                field={{
                  property: `ItemCode${index + 1}`,
                  options: listItem.map(item => ({
                    value: _.capitalize(item.accessorKey as string),
                    label: item.header as string,
                  })),
                  type: 'autocomplete',
                  value: row.itemCode as string,
                  placeholder: t('form.placeholder_select_item'),
                }}
                onChangeEnd={value => {
                  const updatedData = [...dataSource]
                  if (updatedData[index]) {
                    updatedData[index].type = listItem.find(
                      item => item.accessorKey === value
                    )?.type
                  }
                  setDataSource(updatedData)
                }}
                form={form as any}
              />
            </Grid>
            <Grid size={3}>
              <HdsFormInputField
                field={{
                  property: `ItemValue${index + 1}`,
                  required: true,
                  type: row.type as string,
                  value: row.itemValue as string,
                  placeholder: t('form.placeholder_search'),
                }}
                form={form as any}
              />
            </Grid>
            <Grid
              size={2}
              sx={{
                display: 'flex',
                alignItems: 'center',
                justifyContent: 'center',
              }}
            >
              <Controller
                name={`Negation${index + 1}`}
                control={form.control}
                defaultValue={row.negation}
                render={({ field: { onChange, value } }) => (
                  <FormControlLabel
                    control={
                      <Switch
                        checked={value === 'on'}
                        onChange={e => onChange(e.target.checked ? 'on' : '')}
                        size='small'
                      />
                    }
                    label={value === 'on' ? 'No' : ''}
                    labelPlacement='end'
                  />
                )}
              />
            </Grid>
            <Grid size={3}>
              <HdsFormAutocompleteField
                field={{
                  property: `Comparison${index + 1}`,
                  options: comparisonOptions,
                  type: 'autocomplete',
                  value: row.comparison as string,
                }}
                form={form as any}
              />
            </Grid>
            <Grid
              size={1}
              sx={{
                display: 'flex',
                alignItems: 'center',
                justifyContent: 'center',
              }}
            >
              <BootstrapTooltip title={t('search_advance_modal.delete_row')}>
                <IconButton
                  size='small'
                  onClick={() => removeRow(row.id as number)}
                  sx={theme => ({
                    borderRadius: '12px',
                    padding: '12px',
                    color: theme.palette.error.main,
                  })}
                >
                  <MdDelete />
                </IconButton>
              </BootstrapTooltip>
            </Grid>
          </Grid>
        ))}
        <Button
          variant='contained'
          color='primary'
          size='small'
          sx={{ mt: 2 }}
          onClick={addNewRow}
          startIcon={<AddOutlinedIcon fontSize='small' />}
        >
          {t('search_advance_modal.add_new_row')}
        </Button>
      </form>
    </HdsDialogWrapper>
  )
}

export default HdsAdvancedSearchModal
