export interface WeatherResponse {
  city: string
  temperatureC: number
  apparentTemperatureC: number
  relativeHumidityPercent: number
  windSpeedKmh: number
  condition: string
  observedAt: string
}