import * as Yup from 'yup'

// Mirrors the Identity password options in the API. One list drives both the validation and the checklist.
export const PASSWORD_RULES = [
  { label: 'At least 8 characters', pattern: /.{8,}/ },
  { label: 'A lowercase letter', pattern: /[a-z]/ },
  { label: 'An uppercase letter', pattern: /[A-Z]/ },
  { label: 'A number', pattern: /\d/ },
  { label: 'A symbol', pattern: /[^A-Za-z0-9]/ },
]

export const newPasswordFields = {
  password: PASSWORD_RULES.reduce(
    (schema, rule) => schema.matches(rule.pattern, 'The password does not meet every rule yet.'),
    Yup.string().required('Password is required.'),
  ),
  confirmPassword: Yup.string()
    .oneOf([Yup.ref('password')], 'Passwords do not match.')
    .required('Please confirm your password.'),
}
