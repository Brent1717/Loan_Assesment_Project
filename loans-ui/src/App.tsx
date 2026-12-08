import { OwnershipTable } from './OwnershipTable'

function App() {
  return (
    <main>
      <h1>Loan ownership transfers</h1>
      <p>Monthly remaining principal balances (RPB) before and after allocation.</p>
      <OwnershipTable title="Source ownership" endpoint="/api/ownership" />
      <OwnershipTable title="Allocated balances" endpoint="/api/allocations" />
    </main>
  )
}

export default App
