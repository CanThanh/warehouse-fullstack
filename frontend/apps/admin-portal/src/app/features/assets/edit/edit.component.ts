import { Component, EventEmitter, Input, Output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { AssetService, Asset, AssetCategory, Department } from '../../../services/asset.service';
import { DialogModule } from 'primeng/dialog';
import { InputTextModule } from 'primeng/inputtext';
import { TextareaModule } from 'primeng/textarea';
import { InputNumberModule } from 'primeng/inputnumber';
import { SelectModule } from 'primeng/select';
import { DatePickerModule } from 'primeng/datepicker';
import { ButtonModule } from 'primeng/button';
import { ToastModule } from 'primeng/toast';
import { MessageService } from 'primeng/api';
import { TabsModule } from 'primeng/tabs';

@Component({
    selector: 'app-asset-edit', standalone: true,
    imports: [CommonModule, FormsModule, DialogModule, InputTextModule, TextareaModule, InputNumberModule, SelectModule, DatePickerModule, ButtonModule, ToastModule, TabsModule],
    providers: [MessageService], templateUrl: './edit.component.html', styleUrl: './edit.component.css'
})
export class AssetEditComponent {
    @Input() categories: AssetCategory[] = [];
    @Input() departments: Department[] = [];
    @Output() saved = new EventEmitter<void>();
    visible = false; saving = false; assetId = '';
    formData: {
        code: string; name: string; description: string; categoryId: string; departmentId: string;
        originalValue: number; acquisitionDate: Date; usageStartDate: Date | undefined;
        serialNumber: string; model: string; manufacturer: string; location: string; status: number;
        usefulLifeMonths: number; depreciationMethod: number; depreciationRate: number;
        quantity: number; unit: string; warrantyMonths: number;
    } = {
            code: '', name: '', description: '', categoryId: '', departmentId: '',
            originalValue: 0, acquisitionDate: new Date(), usageStartDate: undefined,
            serialNumber: '', model: '', manufacturer: '', location: '', status: 0,
            usefulLifeMonths: 60, depreciationMethod: 0, depreciationRate: 10,
            quantity: 1, unit: '', warrantyMonths: 0
        };
    statusOptions = [
        { label: 'Đang sử dụng', value: 0 }, { label: 'Sửa chữa', value: 1 },
        { label: 'Thanh lý', value: 2 }, { label: 'Lưu kho', value: 3 }
    ];
    depreciationMethods = [
        { label: 'Đường thẳng', value: 0 }, { label: 'Số dư giảm dần', value: 1 }, { label: 'Tổng số năm', value: 2 }
    ];
    constructor(private service: AssetService, private messageService: MessageService) { }
    isValid() { return !!this.formData.code && !!this.formData.name && !!this.formData.categoryId && !!this.formData.departmentId; }
    show(asset: Asset) {
        this.assetId = asset.id;
        this.formData = {
            code: asset.code, name: asset.name, description: asset.description || '', categoryId: asset.categoryId, departmentId: asset.departmentId,
            originalValue: asset.originalValue, acquisitionDate: new Date(asset.acquisitionDate), usageStartDate: asset.usageStartDate ? new Date(asset.usageStartDate) : undefined,
            serialNumber: asset.serialNumber || '', model: asset.model || '', manufacturer: asset.manufacturer || '', location: asset.location || '', status: asset.status,
            usefulLifeMonths: asset.usefulLifeMonths, depreciationMethod: asset.depreciationMethod, depreciationRate: asset.depreciationRate,
            quantity: asset.quantity, unit: asset.unit || '', warrantyMonths: asset.warrantyMonths || 0
        };
        this.visible = true;
    }
    hide() { this.visible = false; }
    onCancel() { this.hide(); }
    onSave() {
        if (!this.isValid()) return; this.saving = true;
        const payload = { ...this.formData, acquisitionDate: this.formData.acquisitionDate.toISOString(), usageStartDate: this.formData.usageStartDate?.toISOString() };
        this.service.updateAsset(this.assetId, payload).subscribe({
            next: () => { this.messageService.add({ severity: 'success', detail: 'Đã cập nhật tài sản' }); this.saving = false; this.hide(); this.saved.emit(); },
            error: () => { this.messageService.add({ severity: 'error', detail: 'Không thể cập nhật tài sản' }); this.saving = false; }
        });
    }
}
