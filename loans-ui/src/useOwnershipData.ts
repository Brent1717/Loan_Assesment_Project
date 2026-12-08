import { useEffect, useState } from 'react'

type OwnershipRow = {
  loanId: string
  startDate: string
  owner: string
  balances: Partial<Record<string, number>>
}

export type OwnershipData = {
  periods: number[]
  rows: OwnershipRow[]
}

type LoadState =
  | { status: 'loading' }
  | { status: 'error'; message: string }
  | { status: 'ready'; data: OwnershipData }

function isObject(value: unknown): value is Record<string, unknown> {
  return typeof value === 'object' && value !== null && !Array.isArray(value)
}

function isPeriod(value: unknown): value is number {
  return typeof value === 'number' && Number.isInteger(value) && /^[1-9]\d{3}(0[1-9]|1[0-2])$/.test(String(value))
}

function isOwnershipData(value: unknown): value is OwnershipData {
  if (!isObject(value) || !Array.isArray(value.periods) || !value.periods.every(isPeriod) ||
      !Array.isArray(value.rows)) return false

  const periods: number[] = value.periods
  if (!periods.every((period, index) => index === 0 || period < periods[index - 1])) return false

  const periodKeys = new Set(periods.map(String))
  return value.rows.every((row: unknown) =>
    isObject(row) &&
    typeof row.loanId === 'string' &&
    typeof row.startDate === 'string' && /^\d{4}-\d{2}-\d{2}$/.test(row.startDate) &&
    typeof row.owner === 'string' &&
    isObject(row.balances) &&
    Object.entries(row.balances).every(([period, balance]) =>
      periodKeys.has(period) && typeof balance === 'number' && Number.isFinite(balance)))
}

async function fetchOwnershipData(endpoint: string, signal: AbortSignal): Promise<OwnershipData> {
  const response = await fetch(endpoint, { signal })
  if (!response.ok) throw new Error(`Request failed (HTTP ${response.status}).`)

  const data: unknown = await response.json()
  if (!isOwnershipData(data)) throw new Error('The API returned an invalid table response.')
  return data
}

export function useOwnershipData(endpoint: string): LoadState {
  const [state, setState] = useState<LoadState>({ status: 'loading' })

  useEffect(() => {
    const controller = new AbortController()
    fetchOwnershipData(endpoint, controller.signal)
      .then(data => {
        if (!controller.signal.aborted) setState({ status: 'ready', data })
      })
      .catch((error: unknown) => {
        if (!controller.signal.aborted) {
          const message = error instanceof Error ? error.message : String(error)
          setState({ status: 'error', message })
        }
      })
    return () => controller.abort()
  }, [endpoint])

  return state
}
