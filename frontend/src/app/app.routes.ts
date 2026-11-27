import { Routes } from '@angular/router';
import { authGuard, roleGuard } from './core/auth.guard';
import { VaiTro } from './core/models';
import { AppShellComponent } from './layout/app-shell.component';
import { GiaoDienDangNhapComponent } from './dang-nhap/giao-dien-dang-nhap.component';
import { TrangChuComponent } from './trang-chu/trang-chu.component';
import { GiaoDienQuanLyTaiKhoanComponent } from './quan-ly/tai-khoan/giao-dien-quan-ly-tai-khoan.component';
import { PheDuyetContainerComponent } from './quan-ly/phe-duyet/phe-duyet-container.component';
import { SachContainerComponent } from './kho/sach/sach-container.component';
import { GiaoDienDonDatNCCComponent } from './kho/don-dat-ncc/giao-dien-don-dat-ncc.component';
import { GiaoDienTiepNhanHangComponent } from './kho/phieu-nhap/giao-dien-tiep-nhan-hang.component';
import { GiaoDienKiemKeComponent } from './kho/kiem-ke/giao-dien-kiem-ke.component';
import { ThuNganTraCuuComponent } from './thu-ngan/tra-cuu/thu-ngan-tra-cuu.component';
import { GiaoDienDonDatSachComponent } from './thu-ngan/don-dat-sach/giao-dien-don-dat-sach.component';
import { GiaoDienBanHangComponent } from './thu-ngan/ban-hang/giao-dien-ban-hang.component';

export const routes: Routes = [
  { path: 'dang-nhap', component: GiaoDienDangNhapComponent },
  {
    path: '',
    component: AppShellComponent,
    canActivate: [authGuard],
    children: [
      { path: '', pathMatch: 'full', redirectTo: 'trang-chu' },
      { path: 'trang-chu', component: TrangChuComponent },

      {
        path: 'quan-ly/tai-khoan',
        component: GiaoDienQuanLyTaiKhoanComponent,
        canActivate: [roleGuard([VaiTro.BanQuanLy])]
      },
      {
        path: 'quan-ly/phe-duyet',
        component: PheDuyetContainerComponent,
        canActivate: [roleGuard([VaiTro.BanQuanLy])]
      },

      {
        path: 'kho/sach',
        component: SachContainerComponent,
        canActivate: [roleGuard([VaiTro.NhanVienKho])]
      },
      {
        path: 'kho/don-dat-ncc',
        component: GiaoDienDonDatNCCComponent,
        canActivate: [roleGuard([VaiTro.NhanVienKho])]
      },
      {
        path: 'kho/phieu-nhap',
        component: GiaoDienTiepNhanHangComponent,
        canActivate: [roleGuard([VaiTro.NhanVienKho])]
      },
      {
        path: 'kho/kiem-ke',
        component: GiaoDienKiemKeComponent,
        canActivate: [roleGuard([VaiTro.NhanVienKho])]
      },

      {
        path: 'thu-ngan/tra-cuu',
        component: ThuNganTraCuuComponent,
        canActivate: [roleGuard([VaiTro.ThuNgan])]
      },
      {
        path: 'thu-ngan/don-dat-sach',
        component: GiaoDienDonDatSachComponent,
        canActivate: [roleGuard([VaiTro.ThuNgan])]
      },
      {
        path: 'thu-ngan/ban-hang',
        component: GiaoDienBanHangComponent,
        canActivate: [roleGuard([VaiTro.ThuNgan])]
      }
    ]
  },
  { path: '**', redirectTo: 'trang-chu' }
];
