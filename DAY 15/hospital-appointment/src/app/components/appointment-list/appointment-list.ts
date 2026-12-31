import { Component, Input, Output, EventEmitter } from '@angular/core';

import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

import { Appointment } from '../../models/appointment';

import { AppointmentCard } from '../appointment-card/appointment-card';

@Component({
  selector: 'app-appointment-list',
  imports: [CommonModule, FormsModule, AppointmentCard],
  templateUrl: './appointment-list.html',
  styleUrl: './appointment-list.css'
})
export class AppointmentList {

  @Input() appointments: Appointment[] = [];

  @Output() cancelAppointment = new EventEmitter<number>();

  searchName = '';

  selectedDepartment = '';

  get filteredAppointments() {

    return this.appointments.filter(a => {

      const nameMatch = a.patientName.toLowerCase()
        .includes(this.searchName.toLowerCase());

      const departmentMatch =
        !this.selectedDepartment ||
        a.department === this.selectedDepartment;

      return nameMatch && departmentMatch;

    });

  }

  cancel(id: number) {
    this.cancelAppointment.emit(id);
  }
}