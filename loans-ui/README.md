# Loan ownership transfers

Start the backend from the solution root:

```powershell
dotnet run --project Loans.Api --no-launch-profile --urls http://localhost:5000
```

In a second terminal, from this folder:

```powershell
npm ci
npm run dev
```

Open the URL Vite prints. Its dev proxy forwards `/api` to the backend on
port 5000. The frontend displays the source and allocated balances without
performing allocation. Run `npm run build` and `npm run lint` to check it.
