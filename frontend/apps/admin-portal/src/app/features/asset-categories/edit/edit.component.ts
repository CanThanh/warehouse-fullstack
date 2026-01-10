import { Component, EventEmitter, Output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { AssetService, AssetCategory } from '../../../services/asset.service';
import { DialogModule } from 'primeng/dialog';
import { InputTextModule } from 'primeng/inputtext';
import { TextareaModule } from 'primeng/textarea';
import { InputNumberModule } from 'primeng/inputnumber';
import { SelectModule } from 'primeng/select';
import { ToggleSwitchModule } from 'primeng/toggleswitch';
import { ButtonModule } from 'primeng/button';
import { ToastModule } from 'primeng/toast';
import { MessageService } from 'primeng/api';

@Component({
    selector: 'app-category-edit', standalone: true,
    imports: [CommonModule, FormsModule, DialogModule, InputTextModule, TextareaModule, InputNumberModule, SelectModule, ToggleSwitchModule, ButtonModule, ToastModule],
    providers: [MessageService], templateUrl: './edit.component.html', styleUrl: './edit.component.css'
})
export class CategoryEditComponent {
    @Output() saved = new EventEmitter<void>();
    visible = false; saving = false; categoryId = '';
    formData = {
        code: '', name: '', description: '',
        defaultUsefulLifeMonths: 60, defaultDepreciationMethod: 0,
        depreciationRate: 10, displayOrder: 0, isActive: true
    };
    depreciationMethods = [
        { label: 'Đường thẳng', value: 0 },
        { label: 'Số dư giảm dần', value: 1 },
        { label: 'Tổng số năm', value: 2 }
    ];
    constructor(private service: AssetService, private messageService: MessageService) { }
    isValid() { return !!this.formData.code && !!this.formData.name; }
    show(category: AssetCategory) {
        this.categoryId = category.id;
        this.formData = {
            code: category.code, name: category.name, description: category.description || '',
            defaultUsefulLifeMonths: category.defaultUsefulLifeMonths, defaultDepreciationMethod: category.defaultDepreciationMethod,
            depreciationRate: category.depreciationRate, displayOrder: category.displayOrder, isActive: category.isActive
        };
        this.visible = true;
    }
    hide() { this.visible = false; }
    onCancel() { this.hide(); }
    onSave() {
        if (!this.isValid()) return; this.saving = true;
        this.service.updateCategory(this.categoryId, this.formData).subscribe({
            next: () => { this.messageService.add({ severity: 'success', detail: 'Đã cập nhật danh mục' }); this.saving = false; this.hide(); this.saved.emit(); },
            error: () => { this.messageService.add({ severity: 'error', detail: 'Không thể cập nhật danh mục' }); this.saving = false; }
        });
    }
}
