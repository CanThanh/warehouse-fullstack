import { Component, Input, Output, EventEmitter, forwardRef, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule, NG_VALUE_ACCESSOR, ControlValueAccessor } from '@angular/forms';
import { Select } from 'primeng/select';

export interface StatusOption {
    label: string;
    value: boolean;
    icon?: string;
    severity?: 'success' | 'danger' | 'warning' | 'info';
}

@Component({
    selector: 'lib-status-select',
    standalone: true,
    imports: [CommonModule, FormsModule, Select],
    templateUrl: './status-select.component.html',
    styleUrl: './status-select.component.css',
    providers: [
        {
            provide: NG_VALUE_ACCESSOR,
            useExisting: forwardRef(() => StatusSelectComponent),
            multi: true
        }
    ]
})
export class StatusSelectComponent implements ControlValueAccessor, OnInit {
    @Input() placeholder = 'Select status';
    @Input() styleClass = 'w-full';
    @Input() activeLabel = 'Active';
    @Input() inactiveLabel = 'Inactive';
    @Output() statusChange = new EventEmitter<boolean>();

    selectedValue: boolean = true;
    statusOptions: StatusOption[] = [];

    private onChange: (value: boolean) => void = () => { };
    private onTouched: () => void = () => { };

    ngOnInit() {
        this.statusOptions = [
            { label: this.activeLabel, value: true, icon: 'pi pi-check-circle', severity: 'success' },
            { label: this.inactiveLabel, value: false, icon: 'pi pi-times-circle', severity: 'danger' }
        ];
    }

    onStatusChange(event: any) {
        this.onChange(event.value);
        this.statusChange.emit(event.value);
    }

    // ControlValueAccessor implementation
    writeValue(value: boolean): void {
        this.selectedValue = value ?? true;
    }

    registerOnChange(fn: (value: boolean) => void): void {
        this.onChange = fn;
    }

    registerOnTouched(fn: () => void): void {
        this.onTouched = fn;
    }

    setDisabledState?(isDisabled: boolean): void {
        // Handle disabled state if needed
    }
}
