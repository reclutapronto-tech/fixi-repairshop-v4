import { useQuery } from '@tanstack/react-query'
import { settingsApi } from '../api/endpoints'
import { setFormatRegion } from './format'

/** Settings of the current branch (readable by every staff member; edited in Configuración). */
export function useShopSettings() {
  const query = useQuery({ queryKey: ['settings'], queryFn: settingsApi.get, staleTime: 5 * 60_000 })
  if (query.data) setFormatRegion(query.data.country, query.data.timeZone)
  return query
}

export function useDefaultCurrency(): string {
  return useShopSettings().data?.defaultCurrency ?? 'MXN'
}

export const CURRENCIES = ['MXN', 'USD', 'ARS']
