import { z } from 'zod';

// Common validation schemas
export const emailSchema = z.string().email('Email không hợp lệ');

export const phoneSchema = z
  .string()
  .regex(/^[0-9+\-\s()]+$/, 'Số điện thoại không hợp lệ')
  .min(10, 'Số điện thoại phải có ít nhất 10 số')
  .max(15, 'Số điện thoại không được quá 15 số');

export const passwordSchema = z
  .string()
  .min(8, 'Mật khẩu phải có ít nhất 8 ký tự')
  .regex(/[A-Z]/, 'Mật khẩu phải có ít nhất 1 chữ hoa')
  .regex(/[a-z]/, 'Mật khẩu phải có ít nhất 1 chữ thường')
  .regex(/[0-9]/, 'Mật khẩu phải có ít nhất 1 số')
  .regex(/[^A-Za-z0-9]/, 'Mật khẩu phải có ít nhất 1 ký tự đặc biệt');

export const codeSchema = z
  .string()
  .min(1, 'Mã không được để trống')
  .max(50, 'Mã không được quá 50 ký tự')
  .regex(/^[A-Z0-9_-]+$/, 'Mã chỉ được chứa chữ hoa, số, dấu gạch dưới và gạch ngang');

export const nameSchema = z
  .string()
  .min(1, 'Tên không được để trống')
  .max(255, 'Tên không được quá 255 ký tự')
  .trim();

export const urlSchema = z.string().url('URL không hợp lệ');

export const numberSchema = z.number().min(0, 'Giá trị phải lớn hơn hoặc bằng 0');

export const positiveNumberSchema = z.number().positive('Giá trị phải lớn hơn 0');

export const dateSchema = z.string().datetime('Ngày tháng không hợp lệ');

// Entity validation schemas
export const userSchema = z.object({
  id: z.string().optional(),
  username: z.string().min(3, 'Tên đăng nhập phải có ít nhất 3 ký tự').max(50),
  email: emailSchema,
  fullName: nameSchema,
  phone: phoneSchema.optional(),
  password: passwordSchema.optional(),
  roles: z.array(z.string()).min(1, 'Phải chọn ít nhất 1 vai trò'),
  isActive: z.boolean().default(true),
});

export const productSchema = z.object({
  id: z.string().optional(),
  code: codeSchema,
  name: nameSchema,
  description: z.string().max(1000).optional(),
  categoryId: z.string().min(1, 'Phải chọn danh mục'),
  unit: z.string().min(1, 'Phải chọn đơn vị'),
  price: positiveNumberSchema,
  cost: numberSchema,
  barcode: z.string().max(50).optional(),
  minStockLevel: numberSchema.default(0),
  maxStockLevel: numberSchema.default(0),
  isActive: z.boolean().default(true),
});

export const categorySchema = z.object({
  id: z.string().optional(),
  code: codeSchema,
  name: nameSchema,
  description: z.string().max(500).optional(),
  parentId: z.string().optional(),
  isActive: z.boolean().default(true),
});

export const supplierSchema = z.object({
  id: z.string().optional(),
  code: codeSchema,
  name: nameSchema,
  contactPerson: nameSchema,
  email: emailSchema,
  phone: phoneSchema,
  address: z.string().min(1, 'Địa chỉ không được để trống').max(500),
  taxCode: z.string().max(20).optional(),
  bankAccount: z.string().max(50).optional(),
  paymentTerms: z.string().max(200).optional(),
  isActive: z.boolean().default(true),
});

export const customerSchema = z.object({
  id: z.string().optional(),
  code: codeSchema,
  name: nameSchema,
  contactPerson: nameSchema,
  email: emailSchema,
  phone: phoneSchema,
  address: z.string().min(1, 'Địa chỉ không được để trống').max(500),
  taxCode: z.string().max(20).optional(),
  customerType: z.enum(['individual', 'company']),
  creditLimit: numberSchema.optional(),
  paymentTerms: z.string().max(200).optional(),
  isActive: z.boolean().default(true),
});

export const salesOrderSchema = z.object({
  id: z.string().optional(),
  orderNumber: z.string().min(1, 'Số đơn hàng không được để trống'),
  customerId: z.string().min(1, 'Phải chọn khách hàng'),
  orderDate: dateSchema,
  deliveryDate: dateSchema.optional(),
  status: z.enum(['draft', 'confirmed', 'processing', 'shipped', 'delivered', 'cancelled']),
  items: z.array(z.object({
    productId: z.string().min(1, 'Phải chọn sản phẩm'),
    quantity: positiveNumberSchema,
    unitPrice: positiveNumberSchema,
    discountPercentage: z.number().min(0).max(100).default(0),
  })).min(1, 'Phải có ít nhất 1 sản phẩm'),
  notes: z.string().max(1000).optional(),
});

// Form validation helpers
export const validateField = <T>(schema: z.ZodSchema<T>, value: unknown): string | undefined => {
  try {
    schema.parse(value);
    return undefined;
  } catch (error) {
    if (error instanceof z.ZodError) {
      return error.errors[0]?.message;
    }
    return 'Dữ liệu không hợp lệ';
  }
};

export const validateForm = <T>(schema: z.ZodSchema<T>, data: unknown): {
  success: boolean;
  data?: T;
  errors?: Record<string, string>;
} => {
  try {
    const validData = schema.parse(data);
    return { success: true, data: validData };
  } catch (error) {
    if (error instanceof z.ZodError) {
      const errors: Record<string, string> = {};
      error.errors.forEach(err => {
        const path = err.path.join('.');
        errors[path] = err.message;
      });
      return { success: false, errors };
    }
    return { success: false, errors: { _form: 'Dữ liệu không hợp lệ' } };
  }
};

// Custom validation functions
export const isValidVietnamesePhone = (phone: string): boolean => {
  const vietnamesePhoneRegex = /^(0|\+84)[3|5|7|8|9][0-9]{8}$/;
  return vietnamesePhoneRegex.test(phone.replace(/\s/g, ''));
};

export const isValidTaxCode = (taxCode: string): boolean => {
  const taxCodeRegex = /^[0-9]{10}(-[0-9]{3})?$/;
  return taxCodeRegex.test(taxCode);
};

export const isValidBankAccount = (account: string): boolean => {
  const bankAccountRegex = /^[0-9]{6,20}$/;
  return bankAccountRegex.test(account);
};

export const isStrongPassword = (password: string): boolean => {
  return passwordSchema.safeParse(password).success;
};

export const sanitizeInput = (input: string): string => {
  return input.trim().replace(/[<>]/g, '');
};

export const normalizeVietnameseText = (text: string): string => {
  return text
    .normalize('NFD')
    .replace(/[\u0300-\u036f]/g, '')
    .toLowerCase();
};
