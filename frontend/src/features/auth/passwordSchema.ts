import * as Yup from 'yup'

// Mirrors the Identity password options in the API
export const newPasswordFields = {
  password: Yup.string()
    .min(8, 'Use at least 8 characters.')
    .matches(/[a-z]/, 'Add a lowercase letter.')
    .matches(/[A-Z]/, 'Add an uppercase letter.')
    .matches(/\d/, 'Add a number.')
    .matches(/[^A-Za-z0-9]/, 'Add a symbol.')
    .required('Password is required.'),
  confirmPassword: Yup.string()
    .oneOf([Yup.ref('password')], 'Passwords do not match.')
    .required('Please confirm your password.'),
}
