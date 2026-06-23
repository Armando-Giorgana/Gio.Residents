import './EventsPage.css'

export default function EventsPage() {
  return (
    <div className="events-page">
      <div className="events-header">
        <div>
          <h1 className="events-title">Events</h1>
          <p className="events-subtitle">Manage community events and activities</p>
        </div>
        <button className="btn-primary">+ New Event</button>
      </div>

      <div className="empty-state">
        <p>No events scheduled yet. Create your first event to get started.</p>
      </div>
    </div>
  )
}
