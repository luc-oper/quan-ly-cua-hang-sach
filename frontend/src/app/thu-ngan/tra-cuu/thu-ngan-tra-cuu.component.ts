import { Component } from '@angular/core';
import { GiaoDienTraCuuSachComponent } from '../../kho/sach/giao-dien-tra-cuu-sach.component';

@Component({
  selector: 'app-thu-ngan-tra-cuu',
  standalone: true,
  imports: [GiaoDienTraCuuSachComponent],
  template: `<app-giao-dien-tra-cuu-sach [hienTieuDeRieng]="true" />`
})
export class ThuNganTraCuuComponent {}
