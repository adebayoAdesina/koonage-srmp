import { Icon } from '@iconify/react'
import { Button } from '@/components/ui/button'
import { Input } from '@/components/ui/input'
import { Select } from '@/components/ui/select'
import { REQUEST_CATEGORIES, REQUEST_PRIORITIES, REQUEST_STATUSES } from './types'

const SELECT_FILTERS = [
  { key: 'status', label: 'Status', all: 'All statuses', options: ['Open', ...REQUEST_STATUSES] },
  { key: 'priority', label: 'Priority', all: 'All priorities', options: REQUEST_PRIORITIES },
  { key: 'category', label: 'Category', all: 'All categories', options: REQUEST_CATEGORIES },
]

export function RequestFilters({
  params,
  onChange,
  onClear,
}: {
  params: URLSearchParams
  onChange: (key: string, value: string) => void
  onClear: () => void
}) {
  return (
    <div className="grid gap-3 p-4 sm:grid-cols-3 lg:grid-cols-[2fr_1fr_1fr_1fr_auto]">
      <Input
        type="search"
        aria-label="Search requests"
        placeholder="Search title, description or ID"
        className="sm:col-span-3 lg:col-span-1"
        value={params.get('q') ?? ''}
        onChange={(event) => onChange('q', event.target.value)}
      />
      {SELECT_FILTERS.map(({ key, label, all, options }) => (
        <Select
          key={key}
          aria-label={label}
          value={params.get(key) ?? ''}
          onChange={(event) => onChange(key, event.target.value)}
        >
          <option value="">{all}</option>
          {options.map((option) => (
            <option key={option} value={option}>{option}</option>
          ))}
        </Select>
      ))}
      {params.size > 0 && (
        <Button variant="ghost" type="button" onClick={onClear}>
          <Icon icon="lucide:x" aria-hidden />
          Clear
        </Button>
      )}
    </div>
  )
}
