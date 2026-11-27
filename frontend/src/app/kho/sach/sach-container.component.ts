import { Component, OnInit, signal } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { LucideAngularModule, Plus } from 'lucide-angular';
import { SegmentedTabItem, SegmentedTabsComponent } from '../../shared/segmented-tabs.component';
import { MtButtonComponent } from '../../shared/mt-button.component';
import { GiaoDienTraCuuSachComponent } from './giao-dien-tra-cuu-sach.component';
import { GiaoDienThemSachComponent } from './giao-dien-them-sach.component';
import { GiaoDienCapNhatSachComponent } from './giao-dien-cap-nhat-sach.component';
import { GiaoDienViTriLuuTruComponent } from './giao-dien-vi-tri-luu-tru.component';
import { GiaoDienNgungKinhDoanhComponent } from './giao-dien-ngung-kinh-doanh.component';

@Component({
  selector: 'app-sach-container',
  standalone: true,
  imports: [
    LucideAngularModule,
    SegmentedTabsComponent,
    MtButtonComponent,
    GiaoDienTraCuuSachComponent,
    GiaoDienThemSachComponent,
    GiaoDienCapNhatSachComponent,
    GiaoDienViTriLuuTruComponent,
    GiaoDienNgungKinhDoanhComponent
  ],
  template: `
    <div class="page-head">
      <div>
        <h2 class="tieu-de-uc">Sách &amp; tồn kho</h2>
        <p class="phu-de-uc">MH04–MH08 · UC03–UC07 · Quản lý danh mục đầu sách, tồn kho và vị trí kệ</p>
      </div>
      @if (activeTab() !== 'them') {
        <app-mt-button variant="primary" (clicked)="activeTab.set('them')">
          <lucide-icon [img]="PlusIcon" [size]="16" />
          <span>Thêm sách mới (UC03)</span>
        </app-mt-button>
      }
    </div>

    <div class="tabs-bar">
      <app-segmented-tabs
        [tabs]="tabs"
        [activeKey]="activeTab()"
        (activeKeyChange)="activeTab.set($event)" />
    </div>

    @switch (activeTab()) {
      @case ('them') { <app-giao-dien-them-sach /> }
      @case ('cap-nhat') { <app-giao-dien-cap-nhat-sach /> }
      @case ('vi-tri') { <app-giao-dien-vi-tri-luu-tru /> }
      @case ('ngung') { <app-giao-dien-ngung-kinh-doanh /> }
      @default { <app-giao-dien-tra-cuu-sach /> }
    }
  `,
  styles: [`
    .page-head {
      display: flex;
      justify-content: space-between;
      align-items: flex-start;
      gap: 16px;
      flex-wrap: wrap;
      margin-bottom: 14px;
    }
    .tabs-bar {
      margin-bottom: 20px;
    }
  `]
})
export class SachContainerComponent implements OnInit {
  readonly PlusIcon = Plus;
  readonly activeTab = signal('tra-cuu');

  readonly tabs: SegmentedTabItem[] = [
    { key: 'tra-cuu', label: 'Tra cứu (UC07)' },
    { key: 'them', label: 'Thêm sách (UC03)' },
    { key: 'cap-nhat', label: 'Cập nhật (UC04)' },
    { key: 'vi-tri', label: 'Vị trí kệ (UC05)' },
    { key: 'ngung', label: 'Ngừng KD (UC06)' }
  ];

  constructor(private route: ActivatedRoute) {}

  ngOnInit(): void {
    this.route.queryParamMap.subscribe((p) => {
      const tab = p.get('tab');
      if (tab && this.tabs.some((t) => t.key === tab)) {
        this.activeTab.set(tab);
      } else {
        this.activeTab.set('tra-cuu');
      }
    });
  }
}
