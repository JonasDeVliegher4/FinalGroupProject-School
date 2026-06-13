package com.example.templateapplication.session

import android.content.Context
import android.util.Log
import okhttp3.Interceptor
import okhttp3.Response

/**
 * Interceptor to add auth token to requests
 * https://medium.com/android-news/token-authorization-with-retrofit-android-oauth-2-0-747995c79720
 *
 * @param context the local context of the app
 */
class AuthInterceptor(context: Context) : Interceptor {
    private val sessionManager = SessionManager(context)

    override fun intercept(chain: Interceptor.Chain): Response {
        val requestBuilder = chain.request().newBuilder()

        // If token has been saved, add it to the request
        sessionManager.fetchAuthToken()?.let {
            requestBuilder.addHeader("Authorization", "Bearer $it")
        }

        Log.i("AuthInterceptor", requestBuilder.build().toString())

        Log.i("AuthInterceptor", requestBuilder.build().headers.toString())

        Log.i("AuthInterceptor", requestBuilder.build().body.toString())
        return chain.proceed(requestBuilder.build())
    }
}
