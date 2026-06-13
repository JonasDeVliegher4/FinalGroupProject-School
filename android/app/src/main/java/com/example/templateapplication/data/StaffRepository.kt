package com.example.templateapplication.data

import com.example.templateapplication.network.appointments.asDomainObjects
import com.example.templateapplication.network.staffs.StaffApiService
import com.example.templateapplication.network.staffs.asDomainObjects
import com.example.templateapplication.network.task.asDomainObjects

interface StaffRepository {
    suspend fun getStaffs(): List<Staff>

    suspend fun insertStaff(staff: Staff)
}

class ApiStaffRepository(private val staffApiService: StaffApiService) : StaffRepository {
    override suspend fun getStaffs(): List<Staff> {
        return staffApiService.getStaffs().staffs.asDomainObjects()
    }

    override suspend fun insertStaff(staff: Staff) {
        TODO("Not yet implemented")
    }
}

/*
class CashingStaffRepository(private val staffDao: StaffDao, private val staffApiService: StaffApiService) : StaffRepository {
    override suspend fun getStaffs() = staffDao.getAll().map { it.asDomainStaffs() }
        .onEach { if (it.isEmpty()) refresh() }
    override suspend fun insertStaff(staff: Staff) {
        staffDao.insert(staff.asDbStaff())
    }

    private suspend fun refresh() {
        // flow {
        //     emit(appointmentApiService.getAppointments())
        // }
        staffApiService.getStaffs().staffs.asDomainObjects().asDbStaffs().forEach { staffDao.insert(it) }
    }
}
*/
