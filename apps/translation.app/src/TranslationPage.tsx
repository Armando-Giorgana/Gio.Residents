import './TranslationPage.css'

export default function TranslationPage() {
  return (
    <div className="translation-page">
      <div className="translation-header">
        <div>
          <h1 className="translation-title">Translation</h1>
          <p className="translation-subtitle">Manage language translations and localization</p>
        </div>
        <button className="btn-primary">+ Add Translation</button>
      </div>

      <div className="empty-state">
        <span className="empty-state-icon">🌐</span>
        <p>No translations yet.</p>
      </div>
    </div>
  )
}
