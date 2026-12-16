import {
  AuthClient,
  UsersClient,
  AuditClient,
  DashboardClient,
  FindingClient,
  UserLinkClient,
  ImageClient
} from './generated-client'


export const apiUrl = 'http://localhost:5001'

const cookieAuth = {
  fetch: (url: RequestInfo, options?: RequestInit) =>
    window.fetch(url, { ...options, credentials: 'include' }),
}

export const authClient = new AuthClient(apiUrl, cookieAuth)
export const usersClient = new UsersClient(apiUrl, cookieAuth)
export const auditClient = new AuditClient(apiUrl, cookieAuth)
export const dashboardClient = new DashboardClient(apiUrl, cookieAuth)
export const findingClient = new FindingClient(apiUrl, cookieAuth)
export const userLinkClient = new UserLinkClient(apiUrl, cookieAuth)
export const imageClient = new ImageClient(apiUrl, cookieAuth)


