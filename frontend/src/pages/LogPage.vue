<template>
  <q-layout view="lHh Lpr lFf">

    <q-header elevated class="bg-primary text-white">
      <q-toolbar>
        <q-btn flat dense round icon="menu" @click="leftDrawerOpen = !leftDrawerOpen" />
        <q-toolbar-title class="text-weight-bold">KGM Kütüphane Bilgi Sistemi</q-toolbar-title>
        <q-chip clickable color="white" text-color="primary" icon="account_circle" class="q-mr-sm text-weight-medium desktop-only">
          {{ kullanici.ad || kullanici.kullaniciAdi }} ({{ kullanici.rol || 'Genel' }})
        </q-chip>
        <q-btn flat round dense :icon="$q.dark.isActive ? 'light_mode' : 'dark_mode'" @click="toggleDarkMode" class="q-mr-sm" />
        <q-btn flat round dense icon="logout" @click="cikisYap" />
      </q-toolbar>
    </q-header>

    <q-drawer v-model="leftDrawerOpen" show-if-above bordered :width="280">
      <div class="q-pa-md bg-primary text-white text-center">
        <q-avatar size="64px" class="q-mb-sm shadow-2">
          <q-icon name="person" size="48px" color="primary" class="bg-white rounded-borders" />
        </q-avatar>
        <div class="text-weight-bold text-subtitle1">
          {{ kullanici.ad && kullanici.soyad ? `${kullanici.ad} ${kullanici.soyad}` : kullanici.kullaniciAdi }}
        </div>
        <div class="text-caption opacity-8">{{ kullanici.birim || 'Karayolları Genel Müdürlüğü' }}</div>
        <q-chip dense size="sm" color="blue-grey-8" text-color="white" class="q-mt-xs">{{ kullanici.rol || 'Genel Okuyucu' }}</q-chip>
      </div>

      <q-list padding class="menu-list">
        <q-item-label header class="text-overline text-grey-7">NAVİGASYON</q-item-label>
        <q-item clickable v-ripple to="/KitapPage" active-class="bg-red-1 text-primary text-weight-bold">
          <q-item-section avatar><q-icon name="menu_book" color="primary" /></q-item-section>
          <q-item-section><q-item-label>Kitap Kataloğu</q-item-label></q-item-section>
        </q-item>
        <q-item clickable v-ripple to="/BenimOdunclerimPage" active-class="bg-teal-1 text-teal-9 text-weight-bold">
          <q-item-section avatar><q-icon name="bookmark" color="teal" /></q-item-section>
          <q-item-section><q-item-label>Ödünç Aldıklarım</q-item-label></q-item-section>
        </q-item>
        <q-item v-if="canSeeAllBorrows" clickable v-ripple to="/OdunclerPage" active-class="bg-orange-1 text-orange-9 text-weight-bold">
          <q-item-section avatar><q-icon name="swap_horiz" color="orange" /></q-item-section>
          <q-item-section><q-item-label>Tüm Ödünçler</q-item-label></q-item-section>
        </q-item>
        <q-separator class="q-my-md" />
        <q-item-label v-if="isSysAdmin" header class="text-overline text-grey-7">YÖNETİM</q-item-label>
        <q-item v-if="isSysAdmin" clickable v-ripple to="/KullaniciPage" active-class="bg-red-1 text-red-10 text-weight-bold">
          <q-item-section avatar><q-icon name="people" color="red-10" /></q-item-section>
          <q-item-section><q-item-label>Kullanıcı Yönetimi</q-item-label></q-item-section>
        </q-item>
        <q-item v-if="isSysAdmin" clickable v-ripple to="/LogPage" active-class="bg-amber-1 text-amber-10 text-weight-bold">
          <q-item-section avatar><q-icon name="history" color="amber-10" /></q-item-section>
          <q-item-section>
            <q-item-label>Log Kayıtları</q-item-label>
            <q-item-label caption>İzleme ve Sistem Logları</q-item-label>
          </q-item-section>
        </q-item>
      </q-list>
      <div class="absolute-bottom text-center q-pa-sm text-caption text-grey-6">KGM Kütüphane v1.0</div>
    </q-drawer>

    <q-page-container>
      <q-page class="q-pa-lg">

        <div class="row items-center justify-between q-mb-lg">
          <div>
            <div class="text-h4 text-weight-bold text-primary">Log Kayıtları</div>
            <div class="text-subtitle2 text-grey-7">Sistemdeki tüm kullanıcı işlem izleme ve sistem loglarını takip edin.</div>
          </div>
        </div>

        <!-- SEKMELER -->
        <q-tabs v-model="aktifSekme" class="text-primary q-mb-lg" active-color="primary" indicator-color="primary" align="left">
          <q-tab name="izleme" icon="track_changes" label="İzleme Logu" />
          <q-tab name="sistem" icon="dns" label="Sistem Logu" />
        </q-tabs>

        <!-- İZLEME LOGU TABLOSU -->
        <q-card v-if="aktifSekme === 'izleme'" flat bordered class="shadow-1">
          <q-table
            title="İzleme Logu (Audit Trail)"
            :rows="izlemeLoglar"
            :columns="izlemeColumns"
            row-key="id"
            :loading="izlemeLoading"
            :filter="izlemeFilter"
            flat
            :pagination="{ rowsPerPage: 20 }"
          >
            <template v-slot:top-right>
              <q-input outlined dense debounce="300" v-model="izlemeFilter" placeholder="Ara..." style="min-width: 250px">
                <template v-slot:append><q-icon name="search" /></template>
              </q-input>
            </template>

            <template v-slot:body-cell-islem="props">
              <q-td :props="props">
                <q-chip
                  dense
                  :color="islemRenk(props.row.islem)"
                  text-color="white"
                  class="q-pa-xs"
                >
                  {{ props.row.islem }}
                </q-chip>
              </q-td>
            </template>
          </q-table>
        </q-card>

        <!-- SİSTEM LOGU TABLOSU -->
        <q-card v-if="aktifSekme === 'sistem'" flat bordered class="shadow-1">
          <q-table
            title="Sistem Logu"
            :rows="sistemLoglar"
            :columns="sistemColumns"
            row-key="id"
            :loading="sistemLoading"
            :filter="sistemFilter"
            flat
            :pagination="{ rowsPerPage: 20 }"
          >
            <template v-slot:top-right>
              <q-input outlined dense debounce="300" v-model="sistemFilter" placeholder="Ara..." style="min-width: 250px">
                <template v-slot:append><q-icon name="search" /></template>
              </q-input>
            </template>

            <template v-slot:body-cell-logSeviye="props">
              <q-td :props="props">
                <q-chip
                  dense
                  :color="seviyeRenk(props.row.logSeviye)"
                  text-color="white"
                  class="q-pa-xs"
                >
                  {{ props.row.logSeviye }}
                </q-chip>
              </q-td>
            </template>
          </q-table>
        </q-card>

      </q-page>
    </q-page-container>
  </q-layout>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { useQuasar } from 'quasar'
import type { QTableColumn } from 'quasar'
import { api } from '../boot/axios'
import { useRouter } from 'vue-router'

const $q = useQuasar()
const router = useRouter()
const leftDrawerOpen = ref(true)
const aktifSekme = ref('izleme')

function toggleDarkMode() {
  $q.dark.toggle()
  localStorage.setItem('darkMode', $q.dark.isActive ? 'true' : 'false')
}

function cikisYap() {
  localStorage.removeItem('token')
  localStorage.removeItem('kullanici')
  void router.push('/LoginPage')
}

const kullanici = JSON.parse(localStorage.getItem('kullanici') || '{}')
const isSysAdmin = kullanici.rol === 'SysAdmin'
const isKutuphaneci = kullanici.rol === 'Kutuphaneci'
const canSeeAllBorrows = isSysAdmin || isKutuphaneci

if (!isSysAdmin) {
  void router.push('/KitapPage')
}

// ==================== İZLEME LOGU ====================
const izlemeLoglar = ref<any[]>([])
const izlemeLoading = ref(false)
const izlemeFilter = ref('')

const izlemeColumns: QTableColumn[] = [
  { name: 'tarih', label: 'Tarih', field: row => row.tarih ? new Date(row.tarih).toLocaleString('tr-TR') : '-', align: 'left', sortable: true },
  { name: 'kullaniciAdi', label: 'Kullanıcı', field: 'kullaniciAdi', align: 'left', sortable: true },
  { name: 'islem', label: 'İşlem', field: 'islem', align: 'center', sortable: true },
  { name: 'detay', label: 'Detay', field: 'detay', align: 'left' },
  { name: 'ipAdresi', label: 'IP Adresi', field: 'ipAdresi', align: 'left' }
]

function islemRenk(islem: string): string {
  if (islem?.includes('BASARILI')) return 'positive'
  if (islem?.includes('BASARISIZ')) return 'negative'
  if (islem?.includes('ODUNC')) return 'info'
  if (islem?.includes('IADE')) return 'teal'
  if (islem?.includes('KITAP_EKLE')) return 'primary'
  if (islem?.includes('KITAP_SIL')) return 'negative'
  return 'blue-grey'
}

// ==================== SİSTEM LOGU ====================
const sistemLoglar = ref<any[]>([])
const sistemLoading = ref(false)
const sistemFilter = ref('')

const sistemColumns: QTableColumn[] = [
  { name: 'tarih', label: 'Tarih', field: row => row.tarih ? new Date(row.tarih).toLocaleString('tr-TR') : '-', align: 'left', sortable: true },
  { name: 'logSeviye', label: 'Seviye', field: 'logSeviye', align: 'center', sortable: true },
  { name: 'mesaj', label: 'Mesaj', field: 'mesaj', align: 'left' },
  { name: 'kaynak', label: 'Kaynak', field: 'kaynak', align: 'left' },
  { name: 'detay', label: 'Detay', field: 'detay', align: 'left' }
]

function seviyeRenk(seviye: string): string {
  if (seviye === 'ERROR') return 'negative'
  if (seviye === 'WARNING') return 'warning'
  return 'info'
}

// ==================== VERİ ÇEKME ====================
async function izlemeLoglariniGetir() {
  izlemeLoading.value = true
  try {
    const response = await api.get('/Log/izleme?adet=500')
    izlemeLoglar.value = response.data
  } catch (error) {
    console.error('İzleme logları alınamadı:', error)
  } finally {
    izlemeLoading.value = false
  }
}

async function sistemLoglariniGetir() {
  sistemLoading.value = true
  try {
    const response = await api.get('/Log/sistem?adet=500')
    sistemLoglar.value = response.data
  } catch (error) {
    console.error('Sistem logları alınamadı:', error)
  } finally {
    sistemLoading.value = false
  }
}

onMounted(() => {
  if (localStorage.getItem('darkMode') === 'true') {
    $q.dark.set(true)
  }
  izlemeLoglariniGetir()
  sistemLoglariniGetir()
})
</script>
