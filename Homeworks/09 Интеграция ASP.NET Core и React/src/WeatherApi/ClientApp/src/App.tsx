import { useEffect, useState } from 'react'
import { getWeather } from './api/weatherClient'
import type { WeatherResponse } from './types/weather'
import './App.css'

function App() {
  const [weather, setWeather] = useState<WeatherResponse | null>(null)
  const [isLoading, setIsLoading] = useState(true)
  const [error, setError] = useState<string | null>(null)
  const [requestNumber, setRequestNumber] = useState(0)

  useEffect(() => {
    const controller = new AbortController()

    async function loadWeather() {
      setIsLoading(true)
      setError(null)

      try {
        setWeather(await getWeather(controller.signal))
      } catch (requestError) {
        if (!controller.signal.aborted) {
          setError(requestError instanceof Error ? requestError.message : 'Не удалось загрузить погоду.')
        }
      } finally {
        if (!controller.signal.aborted) {
          setIsLoading(false)
        }
      }
    }

    void loadWeather()

    return () => controller.abort()
  }, [requestNumber])

  const observedAt = weather
    ? new Intl.DateTimeFormat('ru-RU', { dateStyle: 'long', timeStyle: 'short' }).format(new Date(weather.observedAt))
    : null

  return (
    <main className="weather-page">
      <header className="topbar">
        <a className="brand" href="/" aria-label="Погода — на главную">
          <span className="brand-mark" aria-hidden="true">☼</span>
          <span>Погодная станция</span>
        </a>
        <span className="topbar-label">Данные от Open-Meteo</span>
      </header>

      <section className="weather-content" aria-labelledby="page-title">
        <p className="eyebrow">ПОГОДА СЕЙЧАС</p>
        <h1 id="page-title">Погода в Москве</h1>
        <p className="intro">Актуальные условия получены с backend ASP.NET Core.</p>

        {isLoading && (
          <div className="weather-card state-card" role="status" aria-live="polite">
            <span className="loader" aria-hidden="true" />
            <p>Получаем данные о погоде…</p>
          </div>
        )}

        {!isLoading && error && (
          <div className="weather-card state-card error-card" role="alert">
            <span className="state-icon" aria-hidden="true">!</span>
            <p>{error}</p>
            <button className="retry-button" onClick={() => setRequestNumber((number) => number + 1)}>
              Повторить запрос
            </button>
          </div>
        )}

        {!isLoading && !error && weather && (
          <article className="weather-card" aria-label={`Погода в городе ${weather.city}`}>
            <div className="weather-card-header">
              <div>
                <p className="location-label">СЕЙЧАС В ГОРОДЕ</p>
                <h2>{weather.city}</h2>
              </div>
              <button
                className="refresh-button"
                onClick={() => setRequestNumber((number) => number + 1)}
                aria-label="Обновить погоду"
                title="Обновить погоду"
              >
                ↻
              </button>
            </div>

            <div className="temperature-row">
              <span className="weather-symbol" aria-hidden="true">☀</span>
              <div>
                <p className="temperature">{Math.round(weather.temperatureC)}°</p>
                <p className="condition">{weather.condition}</p>
              </div>
            </div>

            <div className="weather-details">
              <div className="detail-item">
                <span>Ощущается как</span>
                <strong>{Math.round(weather.apparentTemperatureC)}°</strong>
              </div>
              <div className="detail-item">
                <span>Влажность</span>
                <strong>{weather.relativeHumidityPercent}%</strong>
              </div>
              <div className="detail-item">
                <span>Ветер</span>
                <strong>{Math.round(weather.windSpeedKmh)} км/ч</strong>
              </div>
            </div>

            <p className="updated-at">Обновлено: {observedAt}</p>
          </article>
        )}

        <p className="connection-note">
          React обращается к <code>/api/weather</code>; в режиме раздельного размещения запрос разрешён политикой CORS.
        </p>
      </section>
    </main>
  )
}

export default App