
import {
  Component,
  EventEmitter,
  Output,
  ViewChild,
  ElementRef
} from '@angular/core';

import { CommonModule } from '@angular/common';
import { FormsModule, NgForm } from '@angular/forms';

@Component({
  selector: 'app-appointment-form',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './appointment-form.html',
  styleUrl: './appointment-form.css'
})
export class AppointmentForm {

  @Output() appointmentBooked = new EventEmitter<any>();

  @ViewChild('patientNameInput')
  patientNameInput!: ElementRef<HTMLInputElement>;

  formData: any = {
    patientName: '',
    email: '',
    phone: '',
    age: null,
    gender: '',
    department: '',
    doctorName: '',
    appointmentDate: '',
    appointmentTime: '',
    reason: '',
    terms: false
  };

  departments: string[] = [
    'General Medicine',
    'Cardiology',
    'Dermatology',
    'Orthopedics',
    'Neurology'
  ];

  doctorMap: { [key: string]: string[] } = {
    'General Medicine': ['Dr. Anil Kumar', 'Dr. Priya'],
    'Cardiology': ['Dr. Ravi', 'Dr. Meena'],
    'Dermatology': ['Dr. Sushma', 'Dr. Kiran'],
    'Orthopedics': ['Dr. Arjun', 'Dr. Naveen'],
    'Neurology': ['Dr. Lakshmi', 'Dr. Varun']
  };

  today: string = this.getTodayDate();

  get availableDoctors(): string[] {
    return this.doctorMap[this.formData.department] || [];
  }

  getTodayDate(): string {
    const date = new Date();

    const year = date.getFullYear();
    const month = String(date.getMonth() + 1).padStart(2, '0');
    const day = String(date.getDate()).padStart(2, '0');

    return `${year}-${month}-${day}`;
  }

  onDepartmentChange(): void {
    this.formData.doctorName = '';
  }

  submitAppointment(form: NgForm): void {

    if (form.invalid) {
      form.control.markAllAsTouched();
      return;
    }

    const appointment = {
      id: Date.now(),
      ...this.formData,
      status: 'Confirmed'
    };

    this.appointmentBooked.emit(appointment);

    alert('Appointment booked successfully!');

    this.resetAppointmentForm(form);
  }

  resetAppointmentForm(form?: NgForm): void {

    this.formData = {
      patientName: '',
      email: '',
      phone: '',
      age: null,
      gender: '',
      department: '',
      doctorName: '',
      appointmentDate: '',
      appointmentTime: '',
      reason: '',
      terms: false
    };

    if (form) {
      form.resetForm(this.formData);
    }
  }

  focusPatientName(): void {
    this.patientNameInput?.nativeElement.focus();
  }
}
