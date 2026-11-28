<template>
  <q-layout view="lHh Lpr lFf">
    <q-page-container>
      <q-page class="login-page flex flex-center">

        <!-- LOGIN KARTI -->
        <div class="login-container">

          <!-- Üst Kurumsal Banner -->
          <div class="login-header text-center q-pa-lg">
            <div class="row justify-center q-mb-md">
              <q-avatar size="72px" class="shadow-3" style="background: rgba(255,255,255,0.15)">
                <q-icon name="account_balance" size="42px" color="white" />
              </q-avatar>
            </div>
            <div class="text-h5 text-weight-bold text-white" style="letter-spacing: -0.3px">
              T.C. Karayolları Genel Müdürlüğü
            </div>
            <div class="text-subtitle1 text-white" style="opacity: 0.85">
              Kütüphane Bilgi Sistemi
            </div>
            <q-separator dark class="q-mt-md" style="opacity: 0.2" />
          </div>

          <!-- Form Alanı -->
          <q-card flat class="login-form-card">
            <q-card-section class="q-px-lg q-pt-lg q-pb-sm">
              <div class="text-subtitle1 text-weight-medium text-grey-8 q-mb-lg">
                Personel Girişi
              </div>

              <q-input
                v-model="kullaniciAdi"
                label="Kullanıcı Adı"
                outlined
                dense
                class="q-mb-md"
                :rules="[val => !!val || 'Kullanıcı adı zorunludur']"
              >
                <template v-slot:prepend>
                  <q-icon name="person" color="grey-6" />
                </template>
              </q-input>

              <q-input
                v-model="sifre"
                label="Şifre"
                :type="sifreGoster ? 'text' : 'password'"
                outlined
                dense
                :rules="[val => !!val || 'Şifre zorunludur']"
                @keyup.enter="login"
              >
                <template v-slot:prepend>
                  <q-icon name="lock" color="grey-6" />
                </template>
                <template v-slot:append>
                  <q-icon
                    :name="sifreGoster ? 'visibility_off' : 'visibility'"
                    class="cursor-pointer"
                    color="grey-6"
                    @click="sifreGoster = !sifreGoster"
                  />
                </template>
              </q-input>

              <div v-if="hata" class="text-negative text-caption q-mt-sm q-mb-sm">
                <q-icon name="error" size="xs" class="q-mr-xs" />
                {{ hata }}
              </div>
            </q-card-section>

            <q-card-actions class="q-px-lg q-pb-lg">
              <q-btn
                label="Giriş Yap"
                color="primary"
                class="full-width"
                size="md"
                unelevated
                :loading="loading"
                @click="login"
                style="height: 44px; font-weight: 600"
              />
            </q-card-actions>

            <q-separator />

            <div class="text-center q-pa-md text-caption text-grey-5">
              <q-icon name="shield" size="xs" class="q-mr-xs" />
              KGM Güvenli Bağlantı — LDAP / Active Directory
            </div>
          </q-card>
        </div>

      </q-page>
    </q-page-container>
  </q-layout>
</template>

<script setup lang="ts">
import { ref } from 'vue'
import { api } from '../boot/axios'
import { useRouter } from 'vue-router'

const router = useRouter()

const kullaniciAdi = ref('')
const sifre = ref('')
const hata = ref('')
const loading = ref(false)
const sifreGoster = ref(false)

async function login() {
  hata.value = ''

  if (!kullaniciAdi.value || !sifre.value) {
    hata.value = 'Kullanıcı adı ve şifre zorunludur.'
    return
  }

  loading.value = true

  try {
    const response = await api.post('/Auth/login', {
      kullaniciAdi: kullaniciAdi.value,
      sifre: sifre.value
    })

    localStorage.setItem('token', response.data.token)
    localStorage.setItem('kullanici', JSON.stringify(response.data.kullanici))

    await router.push('/KitapPage')
  } catch (error: any) {
    console.error(error)

    if (error.response?.status === 401) {
      hata.value = 'Kullanıcı adı veya şifre hatalı.'
    } else if (error.response?.status === 400) {
      hata.value = error.response?.data || 'Geçersiz giriş bilgileri.'
    } else if (!error.response) {
      hata.value = 'Sunucuya bağlanılamadı. Lütfen ağ bağlantınızı kontrol edin.'
    } else {
      hata.value = `Hata: ${error.response?.status ?? 'Bilinmiyor'} - ${error.response?.data ?? error.message}`
    }
  } finally {
    loading.value = false
  }
}
</script>

<style scoped>
.login-page {
  background: linear-gradient(135deg, #0f2439 0%, #1a3a5c 30%, #2c5282 70%, #1a3a5c 100%);
  min-height: 100vh;
}

.login-container {
  width: 420px;
  max-width: 92vw;
}

.login-header {
  border-radius: 12px 12px 0 0;
}

.login-form-card {
  border-radius: 0 0 12px 12px !important;
  box-shadow: 0 20px 60px rgba(0, 0, 0, 0.3) !important;
}
</style>
