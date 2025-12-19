export interface FieldConvert {
  field: string
  itemCode: string
  comparison: string
}

export const generateFormData = (
  fields: FieldConvert[],
  listSearchData: Record<string, string>
): Record<string, string> => {
  const formData: Record<string, string> = {}

  fields.forEach((item, index) => {
    formData[`ItemCode${index + 1}`] = item.itemCode
    formData[`ItemValue${index + 1}`] = listSearchData[item.field] ?? ''
    formData[`Comparison${index + 1}`] = item.comparison
  })

  return formData
}

export const convertToFormData = (criteria: Record<string, any>): FormData => {
  const formData = new FormData()

  Object.entries(criteria).forEach(([key, value]) => {
    if (value !== undefined && value !== null) {
      formData.append(key, value)
    }
  })

  return formData
}
