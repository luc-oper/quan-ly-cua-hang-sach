import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AuthService } from './auth.service';

export const authGuard: CanActivateFn = () => {
  const auth = inject(AuthService);
  const router = inject(Router);
  if (auth.daDangNhap()) return true;
  return router.createUrlTree(['/dang-nhap']);
};

export function roleGuard(vaiTroChoPhep: string[]): CanActivateFn {
  return () => {
    const auth = inject(AuthService);
    const router = inject(Router);
    if (!auth.daDangNhap()) return router.createUrlTree(['/dang-nhap']);
    if (vaiTroChoPhep.includes(auth.vaiTro())) return true;
    return router.createUrlTree(['/trang-chu']);
  };
}
