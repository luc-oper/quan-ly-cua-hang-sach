import { Component, OnInit, computed, signal } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { ApiService } from '../../core/api.service';
import { SegmentedTabItem, SegmentedTabsComponent } from '../../shared/segmented-tabs.component';
import { GiaoDienDuyetDonDatComponent } from './giao-dien-duyet-don-dat.component';
import { GiaoDienDuyetPhieuNhapComponent } from './giao-dien-duyet-phieu-nhap.component';
import { GiaoDienDuyetKiemKeComponent } from './giao-dien-duyet-kiem-ke.component';

@Component({
  selector: 'app-phe-duyet-container',
  standalone: true,
  imports: [
    SegmentedTabsComponent,
    GiaoDienDuyetDonDatComponent,
    GiaoDienDuyetPhieuNhapComponent,
    GiaoDienDuyetKiemKeComponent
  ],
  template: `
    <h2 class="tieu-de-uc">Trung tâm phê duyệt chứng từ</h2>
    <p class="phu-de-uc">MH15–MH17 · UC09 / UC11 / UC15 · Kiểm tra đối chiếu và phê duyệt theo phân quyền Ban Quản lý</p>

    <div class="tabs-bar">
      <app-segmented-tabs
        [tabs]="tabs()"
        [activeKey]="activeTab()"
        (activeKeyChange)="activeTab.set($event)" />
    </div>

    @switch (activeTab()) {
      @case ('phieu-nhap') { <app-giao-dien-duyet-phieu-nhap /> }
      @case ('kiem-ke') { <app-giao-dien-duyet-kiem-ke /> }
      @default { <app-giao-dien-duyet-don-dat /> }
    }
  `,
  styles: [`
    .tabs-bar {
      margin-bottom: 20px;
    }
  `]
})
export class PheDuyetContainerComponent implements OnInit {
  readonly activeTab = signal('don-dat');
  readonly demDonDat = signal(0);
  readonly demPhieuNhap = signal(0);
  readonly demKiemKe = signal(0);

  readonly tabs = computed<SegmentedTabItem[]>(() => [
    { key: 'don-dat', label: 'Đơn đặt NCC (UC09)', badge: this.demDonDat() },
    { key: 'phieu-nhap', label: 'Phiếu nhập hàng (UC11)', badge: this.demPhieuNhap() },
    { key: 'kiem-ke', label: 'Kiểm kê kho (UC15)', badge: this.demKiemKe() }
  ]);

  constructor(private route: ActivatedRoute, private api: ApiService) {}

  ngOnInit(): void {
    this.route.queryParamMap.subscribe((params) => {
      const tab = params.get('tab');
      if (tab === 'phieu-nhap' || tab === 'kiem-ke' || tab === 'don-dat') {
        this.activeTab.set(tab);
      } else {
        this.activeTab.set('don-dat');
      }
    });

    this.api.layTongQuan().subscribe((tq) => {
      this.demDonDat.set(tq.donDatNCCChoDuyet);
      this.demPhieuNhap.set(tq.phieuNhapChoDuyet);
      this.demKiemKe.set(tq.phieuKiemKeChoDuyet);
    });
  }
}
