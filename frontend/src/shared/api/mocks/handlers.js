import { http, HttpResponse } from 'msw';
import { mockProperties, mockTours, mockRoutes, mockLocations, mockReviews, mockUser } from './fixtures';

const BASE = import.meta.env.VITE_API_BASE_URL || 'http://localhost:5000/api/v1';

function paginate(items, page = 1, pageSize = 20) {
  const p = Number(page);
  const ps = Number(pageSize);
  const start = (p - 1) * ps;
  const sliced = items.slice(start, start + ps);
  return { items: sliced, totalCount: items.length, page: p, pageSize: ps, totalPages: Math.ceil(items.length / ps) };
}

export const handlers = [
  // Properties
  http.get(`${BASE}/properties`, ({ request }) => {
    const url = new URL(request.url);
    let items = [...mockProperties];
    const region = url.searchParams.get('region');
    const type = url.searchParams.get('type');
    const priceMin = url.searchParams.get('priceMin');
    const priceMax = url.searchParams.get('priceMax');
    const sort = url.searchParams.get('sort');
    if (region) items = items.filter((p) => String(p.regionId) === region);
    if (type) items = items.filter((p) => p.type === type);
    if (priceMin) items = items.filter((p) => p.pricePerNight >= Number(priceMin));
    if (priceMax) items = items.filter((p) => p.pricePerNight <= Number(priceMax));
    if (sort === 'priceAsc') items.sort((a, b) => a.pricePerNight - b.pricePerNight);
    else if (sort === 'priceDesc') items.sort((a, b) => b.pricePerNight - a.pricePerNight);
    else if (sort === 'rating') items.sort((a, b) => b.ratingAvg - a.ratingAvg);
    return HttpResponse.json(paginate(items, url.searchParams.get('page'), url.searchParams.get('pageSize')));
  }),

  http.get(`${BASE}/properties/search`, ({ request }) => {
    const url = new URL(request.url);
    const q = url.searchParams.get('q')?.toLowerCase() || '';
    const items = mockProperties.filter((p) =>
      p.title.ru.toLowerCase().includes(q) || p.title.en.toLowerCase().includes(q)
    );
    return HttpResponse.json(paginate(items));
  }),

  http.get(`${BASE}/properties/:id`, ({ params }) => {
    const prop = mockProperties.find((p) => p.id === params.id);
    if (!prop) return HttpResponse.json({ title: 'Not Found', status: 404 }, { status: 404 });
    return HttpResponse.json(prop);
  }),

  http.post(`${BASE}/properties`, async ({ request }) => {
    const body = await request.json();
    return HttpResponse.json({ id: 'p-new-' + Date.now(), ...body, status: 'Draft' }, { status: 201 });
  }),

  http.put(`${BASE}/properties/:id`, async ({ request, params }) => {
    const body = await request.json();
    return HttpResponse.json({ id: params.id, ...body });
  }),

  // Property reviews
  http.get(`${BASE}/properties/:id/reviews`, () => {
    return HttpResponse.json(paginate(mockReviews));
  }),

  // Tours
  http.get(`${BASE}/tours`, ({ request }) => {
    const url = new URL(request.url);
    return HttpResponse.json(paginate(mockTours, url.searchParams.get('page'), url.searchParams.get('pageSize')));
  }),

  http.get(`${BASE}/tours/:id`, ({ params }) => {
    const tour = mockTours.find((t) => t.id === params.id);
    if (!tour) return HttpResponse.json({ title: 'Not Found', status: 404 }, { status: 404 });
    return HttpResponse.json({ ...tour, itineraryDays: [{ dayNumber: 1, title: 'День 1', description: 'Отправление из Душанбе, прибытие в Хорог' }], departures: [{ id: 'd1', startDate: '2026-08-01', seatsTotal: 8, seatsBooked: 3 }, { id: 'd2', startDate: '2026-09-05', seatsTotal: 8, seatsBooked: 1 }] });
  }),

  // Routes
  http.get(`${BASE}/routes`, () => {
    return HttpResponse.json({ items: mockRoutes, totalCount: mockRoutes.length });
  }),

  http.get(`${BASE}/routes/:id`, ({ params }) => {
    const route = mockRoutes.find((r) => r.id === params.id);
    if (!route) return HttpResponse.json({ title: 'Not Found', status: 404 }, { status: 404 });
    return HttpResponse.json(route);
  }),

  http.get(`${BASE}/routes/:id/offline-package`, ({ params }) => {
    // TODO: stub — real implementation requires MapTiler tiles, see README
    return HttpResponse.json({ packageUrl: null, message: 'Offline package not available in development mode' });
  }),

  // Locations / POI
  http.get(`${BASE}/locations`, ({ request }) => {
    const url = new URL(request.url);
    const type = url.searchParams.get('type');
    let items = [...mockLocations];
    if (type) items = items.filter((l) => l.type === type);
    return HttpResponse.json({ items, totalCount: items.length });
  }),

  // Auth
  http.post(`${BASE}/auth/login`, async ({ request }) => {
    const body = await request.json();
    if (body.email && body.password) {
      return HttpResponse.json({ accessToken: 'mock-jwt-access-token', refreshTokenExpiresAt: new Date(Date.now() + 30 * 24 * 60 * 60 * 1000).toISOString() });
    }
    return HttpResponse.json({ type: 'auth-error', title: 'Invalid credentials', status: 401, detail: 'Email or password is incorrect' }, { status: 401 });
  }),

  http.post(`${BASE}/auth/register`, async ({ request }) => {
    return HttpResponse.json({ userId: 'mock-user-' + Date.now() }, { status: 201 });
  }),

  http.post(`${BASE}/auth/login-google`, async () => {
    // TODO: not implemented — requires Google OAuth credentials, see README
    return HttpResponse.json({ type: 'not-implemented', title: 'Google OAuth not available in mock mode', status: 501 }, { status: 501 });
  }),

  http.post(`${BASE}/auth/refresh`, () => {
    return HttpResponse.json({ accessToken: 'mock-jwt-refreshed-token' });
  }),

  http.post(`${BASE}/auth/logout`, () => {
    return new HttpResponse(null, { status: 204 });
  }),

  http.post(`${BASE}/auth/forgot-password`, () => {
    return HttpResponse.json({ message: 'If this email exists, a reset link has been sent.' });
  }),

  http.post(`${BASE}/auth/reset-password`, () => {
    return HttpResponse.json({ message: 'Password reset successful.' });
  }),

  // Users / Profile
  http.get(`${BASE}/users/me`, () => {
    return HttpResponse.json(mockUser);
  }),

  http.patch(`${BASE}/users/me`, async ({ request }) => {
    const body = await request.json();
    return HttpResponse.json({ ...mockUser, ...body });
  }),

  http.get(`${BASE}/users/me/bookings`, () => {
    return HttpResponse.json({ items: [], totalCount: 0, page: 1, pageSize: 20, totalPages: 0 });
  }),

  http.get(`${BASE}/users/me/favorites`, () => {
    return HttpResponse.json([]);
  }),

  http.post(`${BASE}/users/me/favorites`, async ({ request }) => {
    const body = await request.json();
    return HttpResponse.json({ id: 'fav-' + Date.now(), ...body }, { status: 201 });
  }),

  http.delete(`${BASE}/users/me/favorites/:id`, () => {
    return new HttpResponse(null, { status: 204 });
  }),

  // Bookings
  http.post(`${BASE}/bookings`, async ({ request }) => {
    const body = await request.json();
    const holdExpires = new Date(Date.now() + 15 * 60 * 1000).toISOString();
    return HttpResponse.json({ id: 'bk-' + Date.now(), ...body, status: 'Pending', holdExpiresAt: holdExpires, totalPrice: 1050 }, { status: 201 });
  }),

  http.get(`${BASE}/bookings/:id`, ({ params }) => {
    return HttpResponse.json({ id: params.id, status: 'Pending', totalPrice: 1050, checkIn: '2026-08-10', checkOut: '2026-08-15', guestsCount: 2, bookingType: 'Property' });
  }),

  http.post(`${BASE}/bookings/:id/cancel`, () => {
    return HttpResponse.json({ status: 'Cancelled' });
  }),

  http.post(`${BASE}/bookings/:id/review`, async ({ request }) => {
    const body = await request.json();
    return HttpResponse.json({ id: 'rv-' + Date.now(), ...body, status: 'PendingModeration' }, { status: 201 });
  }),

  // Payments
  http.post(`${BASE}/payments/:bookingId/initiate`, ({ params }) => {
    // TODO: mock payment — real Stripe/KortiMilli integration not implemented, see README
    return HttpResponse.json({ paymentUrl: `#mock-payment-for-${params.bookingId}` });
  }),

  http.post(`${BASE}/bookings/:id/confirm-payment`, () => {
    return HttpResponse.json({ status: 'Confirmed' });
  }),

  // GBAO
  http.post(`${BASE}/gbao-applications`, () => {
    return HttpResponse.json({ id: 'gbao-' + Date.now(), status: 'Submitted' }, { status: 201 });
  }),

  http.get(`${BASE}/gbao-applications/me`, () => {
    return HttpResponse.json([]);
  }),

  // Partner
  http.get(`${BASE}/partners/me`, () => {
    return HttpResponse.json({ id: 'pp1', userId: 'u1', businessName: 'Test Partner', partnerType: 'GuestHouse', verificationStatus: 'Verified', ratingAvg: 4.5, reviewsCount: 10 });
  }),

  http.get(`${BASE}/partners/me/bookings`, () => {
    return HttpResponse.json({ items: [], totalCount: 0 });
  }),

  http.post(`${BASE}/routes/:id/status-updates`, async ({ request }) => {
    const body = await request.json();
    return HttpResponse.json({ id: 'su-' + Date.now(), ...body }, { status: 201 });
  }),
];
