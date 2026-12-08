import { useId } from 'react'
import { useOwnershipData } from './useOwnershipData'

type Props = {
  title: string
  endpoint: string
}

export function OwnershipTable({ title, endpoint }: Props) {
  const headingId = useId()
  const state = useOwnershipData(endpoint)

  return (
    <section className="dataset" aria-labelledby={headingId}>
      <h2 id={headingId}>{title}</h2>
      {state.status === 'loading' && <p role="status">Loading...</p>}
      {state.status === 'error' && <p role="alert">Could not load this table: {state.message}</p>}
      {state.status === 'ready' && (state.data.rows.length === 0 ? (
        <p role="status">No ownership rows.</p>
      ) : (
        <div className="table-scroll" role="region" aria-labelledby={headingId} tabIndex={0}>
          <table aria-labelledby={headingId}>
            <thead>
              <tr>
                <th scope="col">Loan</th>
                <th scope="col">Start date</th>
                <th scope="col">Owner</th>
                {state.data.periods.map(period => <th scope="col" key={period}>f{period}</th>)}
              </tr>
            </thead>
            <tbody>
              {state.data.rows.map(row => (
                <tr key={JSON.stringify([row.loanId, row.startDate, row.owner])}>
                  <td>{row.loanId}</td>
                  <td>{row.startDate}</td>
                  <td>{row.owner}</td>
                  {state.data.periods.map(period => (
                    <td className="balance" key={period}>{row.balances[period] ?? ''}</td>
                  ))}
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      ))}
    </section>
  )
}
