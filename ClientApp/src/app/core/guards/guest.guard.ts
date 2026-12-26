import { inject } from '@angular/core';
import { CanMatchFn } from '@angular/router';
import { map, take } from 'rxjs';
import { AuthService } from '../services/auth.service';

/**
 * Matches a route only for visitors who are not signed in, so the same URL can
 * show the public landing page to them and the dashboard to signed-in users.
 */
export const guestGuard: CanMatchFn = () =>
  inject(AuthService).isAuthenticated$.pipe(
    take(1),
    map((isAuthenticated) => !isAuthenticated),
  );
