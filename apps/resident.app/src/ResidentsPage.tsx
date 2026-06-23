import './ResidentsPage.css'

interface Resident {
  id: number
  name: string
  type: 'Home' | 'Department'
}

const mockResidents: Resident[] = [
  { id: 1, name: 'Alice Johnson', type: 'Home' },
  { id: 2, name: 'Bob Martinez', type: 'Department' },
  { id: 3, name: 'Carol Lee', type: 'Home' },
  { id: 4, name: 'David Kim', type: 'Department' },
]

export default function ResidentsPage() {
  return (
    <div className="residents-page">
      <div className="residents-header">
        <div>
          <h1 className="residents-title">Residents</h1>
          <p className="residents-subtitle">{mockResidents.length} residents registered</p>
        </div>
        <button className="btn-primary">+ Add Resident</button>
      </div>

      <div className="residents-table-wrapper">
        <table className="residents-table">
          <thead>
            <tr>
              <th>ID</th>
              <th>Name</th>
              <th>Type</th>
              <th>Actions</th>
            </tr>
          </thead>
          <tbody>
            {mockResidents.map((resident) => (
              <tr key={resident.id}>
                <td className="td-id">#{resident.id}</td>
                <td className="td-name">{resident.name}</td>
                <td>
                  <span className={`badge badge--${resident.type.toLowerCase()}`}>
                    {resident.type}
                  </span>
                </td>
                <td>
                  <button className="btn-ghost">Edit</button>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
    </div>
  )
}
