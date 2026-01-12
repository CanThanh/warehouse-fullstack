import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { AssetService, Asset } from '../../../services/asset.service';
import { DialogModule } from 'primeng/dialog';
import { ButtonModule } from 'primeng/button';
import { TagModule } from 'primeng/tag';
import { TabsModule } from 'primeng/tabs';

@Component({
    selector: 'app-asset-detail', standalone: true,
    imports: [CommonModule, DialogModule, ButtonModule, TagModule, TabsModule],
    templateUrl: './detail.component.html', styleUrl: './detail.component.css'
})
export class AssetDetailComponent {
    visible = false;
    asset: Asset | null = null;
    qrCodeUrl = '';
    barcodeUrl = '';
    statusOptions = [
        { label: 'Đang sử dụng', value: 0, severity: 'success' },
        { label: 'Sửa chữa', value: 1, severity: 'warning' },
        { label: 'Thanh lý', value: 2, severity: 'danger' },
        { label: 'Lưu kho', value: 3, severity: 'info' }
    ];
    depreciationMethods = ['Đường thẳng', 'Số dư giảm dần', 'Tổng số năm'];

    constructor(private service: AssetService) { }

    show(asset: Asset) {
        this.asset = asset;
        this.visible = true;
        this.loadImages(asset.id);
    }

    private loadImages(assetId: string) {
        this.qrCodeUrl = '';
        this.barcodeUrl = '';

        this.service.getQRCode(assetId).subscribe({
            next: (blob) => this.blobToDataUrl(blob, url => this.qrCodeUrl = url),
            error: () => this.qrCodeUrl = ''
        });

        this.service.getBarcode(assetId).subscribe({
            next: (blob) => this.blobToDataUrl(blob, url => this.barcodeUrl = url),
            error: () => this.barcodeUrl = ''
        });
    }

    private blobToDataUrl(blob: Blob, callback: (url: string) => void) {
        const reader = new FileReader();
        reader.onloadend = () => callback(reader.result as string);
        reader.readAsDataURL(blob);
    }

    hide() { this.visible = false; }

    getStatusInfo(status: number) { return this.statusOptions.find(s => s.value === status) || this.statusOptions[0]; }

    formatCurrency(value: number) { return new Intl.NumberFormat('vi-VN', { style: 'currency', currency: 'VND' }).format(value); }

    formatDate(dateStr: string) { return new Date(dateStr).toLocaleDateString('vi-VN'); }

    printQR() {
        const printWindow = window.open('', '', 'width=400,height=400');
        if (printWindow) {
            printWindow.document.write(`<html><head><title>QR Code - ${this.asset?.code}</title></head><body style="text-align:center;padding:20px;">
                <h3>${this.asset?.name}</h3><p>Mã: ${this.asset?.code}</p>
                <img src="${this.qrCodeUrl}" style="width:200px;height:200px;" />
                <script>setTimeout(() => { window.print(); window.close(); }, 500);</script>
            </body></html>`);
        }
    }
}
