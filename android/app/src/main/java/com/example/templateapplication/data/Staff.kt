package com.example.templateapplication.data

data class Staff(
    val id: Int,
    val firstName: String,
    val lastName: String,
) {
    override fun toString() = "$firstName $lastName"
    override fun hashCode(): Int {
        return id
    }

    override fun equals(obj: Any?): Boolean {
        if (this === obj) return true
        if (obj == null) return false
        if (javaClass != obj.javaClass) return false
        val other = obj as Staff
        return id == other.id
    }
}
