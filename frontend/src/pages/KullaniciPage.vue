<template>
  <q-layout view="lHh Lpr lFf">

    <!-- ÜST MENÜ (HEADER) -->
    <q-header elevated class="bg-primary text-white">
      <q-toolbar>
        <q-btn flat dense round icon="menu" aria-label="Menu" @click="leftDrawerOpen = !leftDrawerOpen" />
        <q-toolbar-title class="text-weight-bold">📚 KGM Kütüphane Bilgi Sistemi</q-toolbar-title>
        <q-chip clickable color="white" text-color="primary" icon="account_circle" class="q-mr-sm text-weight-medium desktop-only">
          {{ kullanici.ad || kullanici.kullaniciAdi }} ({{ kullanici.rol || 'Genel' }})
        </q-chip>
        <q-btn flat round dense :icon="$q.dark.isActive ? 'light_mode' : 'dark_mode'" @click="toggleDarkMode" class="q-mr-sm">
          <q-tooltip>{{ $q.dark.isActive ? 'Aydınlık Mod' : 'Karanlık Mod' }}</q-tooltip>
        </q-btn>
        <q-btn flat round dense icon="logout" @click="cikisYap">
          <q-tooltip>Çıkış Yap</q-tooltip>
        </q-btn>
      </q-toolbar>
    </q-header>

    <!-- SOL YAN MENÜ (DRAWER SIDEBAR) -->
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
          <q-item-section>
            <q-item-label>Kitap Kataloğu</q-item-label>
            <q-item-label caption>Tüm kitapları inceleyin</q-item-label>
          </q-item-section>
        </q-item>
        <q-item clickable v-ripple to="/BenimOdunclerimPage" active-class="bg-teal-1 text-teal-9 text-weight-bold">
          <q-item-section avatar><q-icon name="bookmark" color="teal" /></q-item-section>
          <q-item-section>
            <q-item-label>Ödünç Aldıklarım</q-item-label>
            <q-item-label caption>Aktif ve geçmiş ödünçleriniz</q-item-label>
          </q-item-section>
        </q-item>
        <q-item v-if="canSeeAllBorrows" clickable v-ripple to="/OdunclerPage" active-class="bg-orange-1 text-orange-9 text-weight-bold">
          <q-item-section avatar><q-icon name="swap_horiz" color="orange" /></q-item-section>
          <q-item-section>
            <q-item-label>Tüm Ödünçler</q-item-label>
            <q-item-label caption>Tüm personel ödünç takibi</q-item-label>
          </q-item-section>
        </q-item>
        <q-separator class="q-my-md" />
        <q-item-label v-if="isSysAdmin" header class="text-overline text-grey-7">YÖNETİM</q-item-label>
        <q-item v-if="isSysAdmin" clickable v-ripple to="/KullaniciPage" active-class="bg-red-1 text-red-10 text-weight-bold">
          <q-item-section avatar><q-icon name="people" color="red-10" /></q-item-section>
          <q-item-section>
            <q-item-label>Kullanıcı Yönetimi</q-item-label>
            <q-item-label caption>Personel ve rol yetkileri</q-item-label>
          </q-item-section>
        </q-item>
      </q-list>
      <div class="absolute-bottom text-center q-pa-sm text-caption text-grey-6 border-top">KGM Kütüphane v1.0</div>
    </q-drawer>

    <!-- SAYFA İÇERİĞİ -->
    <q-page-container>
      <q-page class="q-pa-lg">

        <div class="row items-center justify-between q-mb-lg">
          <div>
            <div class="text-h4 text-weight-bold text-primary">Kullanıcı Yönetimi</div>
            <div class="text-subtitle2 text-grey-7">Sistemdeki tüm KGM personellerini listeleyin, yeni kullanıcı ekleyin veya rol yetkilerini değiştirin.</div>
          </div>
          <q-btn label="Yeni Kullanıcı Ekle" color="primary" icon="person_add" unelevated class="q-px-md" @click="kullaniciEkleDialog = true" />
        </div>

        <!-- KULLANICI TABLOSU -->
        <q-card flat bordered class="shadow-1">
          <q-table
            title="Sistem Kullanıcıları"
            :rows="kullanicilar"
            :columns="columns"
            row-key="id"
            :loading="loading"
            :filter="filter"
            flat
          >
            <template v-slot:top-right>
              <q-input outlined dense debounce="300" v-model="filter" placeholder="Kullanıcı Ara..." style="min-width: 250px">
                <template v-slot:append><q-icon name="search" /></template>
              </q-input>
            </template>

            <template v-slot:body-cell-birim="props">
              <q-td :props="props">
                <q-chip dense color="blue-grey-2" text-color="blue-grey-9" icon="business" class="q-pa-xs">
                  {{ props.row.birimAdi || 'Belirtilmemiş' }}
                </q-chip>
              </q-td>
            </template>

            <template v-slot:body-cell-rol="props">
              <q-td :props="props">
                <q-chip
                  dense
                  :color="props.row.rolAdi === 'SysAdmin' ? 'red-10' : (props.row.rolAdi === 'Kutuphaneci' ? 'secondary' : 'blue-grey')"
                  text-color="white"
                  icon="shield"
                  class="q-pa-xs"
                >
                  {{ props.row.rolAdi || 'Genel' }}
                </q-chip>
              </q-td>
            </template>

            <template v-slot:body-cell-actions="props">
              <q-td :props="props">
                <q-btn flat round color="orange" icon="edit" @click="kullaniciGuncelleFormunuAc(props.row)">
                  <q-tooltip>Düzenle / Rol Değiştir</q-tooltip>
                </q-btn>
              </q-td>
            </template>
          </q-table>
        </q-card>

        <!-- KULLANICI EKLE DIALOG -->
        <q-dialog v-model="kullaniciEkleDialog">
          <q-card style="width: 500px; max-width: 90vw">
            <q-card-section class="bg-primary text-white">
              <div class="text-h6">Yeni Kullanıcı Ekle</div>
            </q-card-section>
            <q-card-section class="q-pt-lg">
              <q-input v-model="yeniKullanici.kullaniciAdi" label="Kullanıcı Adı" outlined class="q-mb-md" :rules="[val => !!val || 'Kullanıcı adı zorunludur']" />
              <q-input v-model="yeniKullanici.ad" label="Ad" outlined class="q-mb-md" />
              <q-input v-model="yeniKullanici.soyad" label="Soyad" outlined class="q-mb-md" />
              <q-select
                v-model="yeniKullanici.birimID"
                :options="birimSecenekleri"
                option-value="id"
                option-label="birimAdi"
                emit-value
                map-options
                label="Çalıştığı Birim"
                outlined
                class="q-mb-md"
              />
              <q-select
                v-model="yeniKullanici.rolID"
                :options="rolSecenekleri"
                option-value="id"
                option-label="label"
                emit-value
                map-options
                label="Kullanıcı Rolü"
                outlined
                class="q-mb-md"
              />
            </q-card-section>
            <q-card-actions align="right" class="q-pa-md">
              <q-btn flat label="İptal" color="negative" v-close-popup />
              <q-btn label="Kaydet" color="primary" unelevated :loading="eklemeLoading" @click="kullaniciEkle" />
            </q-card-actions>
          </q-card>
        </q-dialog>

        <!-- KULLANICI GÜNCELLE DIALOG -->
        <q-dialog v-model="kullaniciGuncelleDialog">
          <q-card style="width: 500px; max-width: 90vw">
            <q-card-section class="bg-secondary text-white">
              <div class="text-h6">Kullanıcı Düzenle</div>
            </q-card-section>
            <q-card-section class="q-pt-lg">
              <q-input v-model="guncellenecekKullanici.kullaniciAdi" label="Kullanıcı Adı" outlined class="q-mb-md" />
              <q-input v-model="guncellenecekKullanici.ad" label="Ad" outlined class="q-mb-md" />
              <q-input v-model="guncellenecekKullanici.soyad" label="Soyad" outlined class="q-mb-md" />
              <q-select
                v-model="guncellenecekKullanici.birimID"
                :options="birimSecenekleri"
                option-value="id"
                option-label="birimAdi"
                emit-value
                map-options
                label="Çalıştığı Birim"
                outlined
                class="q-mb-md"
              />
              <q-select
                v-model="guncellenecekKullanici.rolID"
                :options="rolSecenekleri"
                option-value="id"
                option-label="label"
                emit-value
                map-options
                label="Kullanıcı Rolü"
                outlined
                class="q-mb-md"
              />
            </q-card-section>
            <q-card-actions align="right" class="q-pa-md">
              <q-btn flat label="İptal" color="negative" v-close-popup />
              <q-btn label="Güncelle" color="secondary" text-color="white" unelevated :loading="guncellemeLoading" @click="kullaniciGuncelle" />
            </q-card-actions>
          </q-card>
        </q-dialog>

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

const kullanicilar = ref<any[]>([])
const birimSecenekleri = ref<any[]>([])
const filter = ref('')
const loading = ref(false)
const eklemeLoading = ref(false)
const guncellemeLoading = ref(false)

const kullaniciEkleDialog = ref(false)
const kullaniciGuncelleDialog = ref(false)

const rolSecenekleri = [
  { id: 1, label: 'SysAdmin (Tam Yetkili Yönetici)' },
  { id: 2, label: 'Kütüphaneci (Kitap ve Ödünç Yöneticisi)' },
  { id: 3, label: 'Genel (Okuyucu)' }
]

const yeniKullanici = ref({
  kullaniciAdi: '',
  ad: '',
  soyad: '',
  birimID: 1,
  durumID: 1,
  rolID: 3
})

const guncellenecekKullanici = ref({
  id: 0,
  kullaniciAdi: '',
  ad: '',
  soyad: '',
  birimID: 1,
  durumID: 1,
  rolID: 3
})

const columns: QTableColumn[] = [
  { name: 'kullaniciAdi', label: 'Kullanıcı Adı', field: row => row.kullaniciAdi || row.KullaniciAdi, align: 'left', sortable: true },
  { name: 'adSoyad', label: 'Ad Soyad', field: row => `${row.ad || row.Ad || ''} ${row.soyad || row.Soyad || ''}`.trim() || '-', align: 'left', sortable: true },
  { name: 'birim', label: 'Birim', field: row => row.birimAdi || row.BirimAdi || 'Belirtilmemiş', align: 'left', sortable: true },
  { name: 'rol', label: 'Rol', field: row => row.rolAdi || row.RolAdi || 'Genel', align: 'center', sortable: true },
  { name: 'actions', label: 'İşlemler', field: 'actions', align: 'center' }
]

// ==================== BİRİM LİSTESİ ====================

async function birimleriGetir() {
  try {
    const response = await api.get('/Birim')
    birimSecenekleri.value = response.data
  } catch (error) {
    console.error('Birimler alınamadı:', error)
    $q.notify({ type: 'negative', message: 'Birim listesi yüklenemedi.' })
  }
}

// ==================== KULLANICI LİSTESİ ====================

async function kullanicilariGetir() {
  loading.value = true
  try {
    const response = await api.get('/Kullanici')
    kullanicilar.value = response.data
  } catch (error) {
    console.error('Kullanıcılar alınamadı:', error)
    $q.notify({ type: 'negative', message: 'Kullanıcılar yüklenirken bir hata oluştu.' })
  } finally {
    loading.value = false
  }
}

async function kullaniciEkle() {
  if (!yeniKullanici.value.kullaniciAdi) {
    $q.notify({ type: 'warning', message: 'Kullanıcı adı zorunludur.' })
    return
  }
  eklemeLoading.value = true
  try {
    await api.post('/Kullanici', yeniKullanici.value)
    $q.notify({ type: 'positive', message: 'Kullanıcı başarıyla eklendi.' })
    kullaniciEkleDialog.value = false
    yeniKullanici.value = { kullaniciAdi: '', ad: '', soyad: '', birimID: 1, durumID: 1, rolID: 3 }
    await kullanicilariGetir()
  } catch (error: any) {
    console.error('Kullanıcı eklenemedi:', error)
    $q.notify({ type: 'negative', message: error.response?.data || 'Kullanıcı eklenirken bir hata oluştu.' })
  } finally {
    eklemeLoading.value = false
  }
}

function kullaniciGuncelleFormunuAc(user: any) {
  const userId = user.id ?? user.ID ?? user.Id
  guncellenecekKullanici.value = {
    id: userId,
    kullaniciAdi: user.kullaniciAdi || user.KullaniciAdi || '',
    ad: user.ad || user.Ad || '',
    soyad: user.soyad || user.Soyad || '',
    birimID: user.birimID || user.BirimID || 1,
    durumID: user.durumID || user.DurumID || 1,
    rolID: user.rolID || user.RolID || 3
  }
  kullaniciGuncelleDialog.value = true
}

async function kullaniciGuncelle() {
  guncellemeLoading.value = true
  try {
    await api.put(`/Kullanici/${guncellenecekKullanici.value.id}`, {
      kullaniciAdi: guncellenecekKullanici.value.kullaniciAdi,
      ad: guncellenecekKullanici.value.ad,
      soyad: guncellenecekKullanici.value.soyad,
      birimID: guncellenecekKullanici.value.birimID,
      durumID: guncellenecekKullanici.value.durumID,
      rolID: guncellenecekKullanici.value.rolID
    })
    $q.notify({ type: 'positive', message: 'Kullanıcı bilgileri ve rolü güncellendi.' })
    kullaniciGuncelleDialog.value = false
    await kullanicilariGetir()
  } catch (error: any) {
    console.error('Kullanıcı güncellenemedi:', error)
    $q.notify({ type: 'negative', message: error.response?.data || 'Kullanıcı güncellenirken bir hata oluştu.' })
  } finally {
    guncellemeLoading.value = false
  }
}

onMounted(() => {
  if (localStorage.getItem('darkMode') === 'true') {
    $q.dark.set(true)
  }
  kullanicilariGetir()
  birimleriGetir()
})
</script>
