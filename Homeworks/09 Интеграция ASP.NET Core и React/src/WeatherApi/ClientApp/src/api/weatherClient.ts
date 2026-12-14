import type { WeatherResponse } from '../types/weather'

const apiBaseUrl = (import.meta.env.VITE_API_BASE_URL || '').replace(/\/$/, '')

export async function getWeather(signal: AbortSignal): Promise<WeatherResponse> {
  const response = await fetch(`${apiBaseUrl}/api/weather`, { signal })

  if (!response.ok) {
    throw new Error('Не удалось загрузить погоду. Попробуйте ещё раз.')
  }

  return response.json() as Promise<WeatherResponse>
}