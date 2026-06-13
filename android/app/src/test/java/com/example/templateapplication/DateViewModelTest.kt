package com.example.templateapplication
import com.example.templateapplication.extentions.getFullDay
import com.example.templateapplication.extentions.getFullMonth
import com.example.templateapplication.extentions.getFullYear
import com.example.templateapplication.viewmodels.DateViewModel
import org.junit.Assert.* // ktlint-disable no-wildcard-imports
import org.junit.Test
import java.util.Calendar
import java.util.Date

class DateViewModelTest {
    private val viewModel = DateViewModel()

    @Test
    fun dateViewModel_Initialization_Date() {
        val currentDate = Date()
        val dateViewModelDate = viewModel.dateState.value.toDate()
        assertEquals(currentDate.getFullDay(), dateViewModelDate.getFullDay())
        assertEquals(currentDate.getFullMonth(), dateViewModelDate.getFullMonth())
        assertEquals(currentDate.getFullYear(), dateViewModelDate.getFullYear())
    }

    @Test
    fun dateViewModel_goMonthBack_Date() {
        val cal: Calendar = Calendar.getInstance()
        cal.add(Calendar.MONTH, -1)
        val currentDate: Date = cal.getTime()
        viewModel.goMonthBack()
        val dateViewModelDate = viewModel.dateState.value.toDate()

        assertEquals(currentDate.getFullMonth(), dateViewModelDate.getFullMonth())
        assertEquals(currentDate.getFullYear(), dateViewModelDate.getFullYear())
    }

    @Test
    fun dateViewModel_goMonthForward_Date() {
        val cal: Calendar = Calendar.getInstance()
        cal.add(Calendar.MONTH, 1)
        val currentDate: Date = cal.getTime()
        viewModel.goMonthForward()
        val dateViewModelDate = viewModel.dateState.value.toDate()

        assertEquals(currentDate.getFullMonth(), dateViewModelDate.getFullMonth())
        assertEquals(currentDate.getFullYear(), dateViewModelDate.getFullYear())
    }

    @Test
    fun dateViewModel_goWeekBack_Date() {
        val cal: Calendar = Calendar.getInstance()
        cal.add(Calendar.WEEK_OF_MONTH, -1)
        val currentDate: Date = cal.getTime()

        viewModel.goWeekBack()
        val dateViewModelDate = viewModel.dateState.value.toDate()

        assertEquals(currentDate.getFullDay(), dateViewModelDate.getFullDay())
        assertEquals(currentDate.getFullMonth(), dateViewModelDate.getFullMonth())
        assertEquals(currentDate.getFullYear(), dateViewModelDate.getFullYear())
    }

    @Test
    fun dateViewModel_goWeekForward_Date() {
        val cal: Calendar = Calendar.getInstance()
        cal.add(Calendar.WEEK_OF_MONTH, 1)
        val currentDate: Date = cal.getTime()

        viewModel.goWeekForward()
        val dateViewModelDate = viewModel.dateState.value.toDate()

        assertEquals(currentDate.getFullDay(), dateViewModelDate.getFullDay())
        assertEquals(currentDate.getFullMonth(), dateViewModelDate.getFullMonth())
        assertEquals(currentDate.getFullYear(), dateViewModelDate.getFullYear())
    }

    @Test
    fun dateViewModel_SelectDay_Day() {
        viewModel.selectDay(10)
        val dateViewModelDate = viewModel.dateState.value.toDate()

        assertEquals("10", dateViewModelDate.getFullDay())
    }

    @Test
    fun dateViewModel_SelectYear_Year() {
        viewModel.selectYear(1999)
        val dateViewModelDate = viewModel.dateState.value.toDate()

        assertEquals("1999", dateViewModelDate.getFullYear())
    }

    @Test
    fun dateViewModel_SelectDate_Date() {
        viewModel.selectDate(10, 11 - 1, 2022)
        val dateViewModelDate = viewModel.dateState.value.toDate()

        assertEquals("10", dateViewModelDate.getFullDay())
        assertEquals("11", dateViewModelDate.getFullMonth())
        assertEquals("2022", dateViewModelDate.getFullYear())
    }
}
