<template>
  <q-layout view="lHh Lpr lFf">

    <!-- ÜST MENÜ (HEADER) -->
    <q-header elevated class="bg-primary text-white">
      <q-toolbar>
        <q-btn
          flat
          dense
          round
          icon="menu"
          aria-label="Menu"
          @click="leftDrawerOpen = !leftDrawerOpen"
        />

        <q-toolbar-title class="text-weight-bold">
          KGM Kütüphane Bilgi Sistemi
        </q-toolbar-title>

        <q-chip
          clickable
          color="white"
          text-color="primary"
          icon="account_circle"
          class="q-mr-sm text-weight-medium desktop-only"
        >
          {{ kullanici.ad || kullanici.kullaniciAdi }} ({{ kullanici.rol || 'Genel' }})
        </q-chip>

        <q-btn
          flat
          round
          dense
          :icon="$q.dark.isActive ? 'light_mode' : 'dark_mode'"
          @click="toggleDarkMode"
          class="q-mr-sm"
        >
          <q-tooltip>{{ $q.dark.isActive ? 'Aydınlık Mod' : 'Karanlık Mod' }}</q-tooltip>
        </q-btn>

        <q-btn
          flat
          round
          dense
          icon="logout"
          @click="cikisYap"
        >
          <q-tooltip>Çıkış Yap</q-tooltip>
        </q-btn>
      </q-toolbar>
    </q-header>

    <!-- SOL YAN MENÜ (DRAWER SIDEBAR) -->
    <q-drawer
      v-model="leftDrawerOpen"
      show-if-above
      bordered
      :width="280"
    >
      <!-- Kullanıcı Banner -->
      <div class="q-pa-md bg-primary text-white text-center">
        <q-avatar size="64px" class="q-mb-sm shadow-2">
          <q-icon name="person" size="48px" color="primary" class="bg-white rounded-borders" />
        </q-avatar>
        <div class="text-weight-bold text-subtitle1">
          {{ kullanici.ad && kullanici.soyad ? `${kullanici.ad} ${kullanici.soyad}` : kullanici.kullaniciAdi }}
        </div>
        <div class="text-caption opacity-8">
          {{ kullanici.birim || 'Karayolları Genel Müdürlüğü' }}
        </div>
        <q-chip
          dense
          size="sm"
          color="blue-grey-8"
          text-color="white"
          class="q-mt-xs"
        >
          {{ kullanici.rol || 'Genel Okuyucu' }}
        </q-chip>
      </div>

      <!-- Menü Listesi -->
      <q-list padding class="menu-list">
        <q-item-label header class="text-overline text-grey-7">
          NAVİGASYON
        </q-item-label>

        <q-item
          clickable
          v-ripple
          to="/KitapPage"
          active-class="bg-red-1 text-primary text-weight-bold"
        >
          <q-item-section avatar>
            <q-icon name="menu_book" color="primary" />
          </q-item-section>
          <q-item-section>
            <q-item-label>Kitap Kataloğu</q-item-label>
            <q-item-label caption>Tüm kitapları inceleyin</q-item-label>
          </q-item-section>
        </q-item>

        <q-item
          clickable
          v-ripple
          to="/BenimOdunclerimPage"
          active-class="bg-teal-1 text-teal-9 text-weight-bold"
        >
          <q-item-section avatar>
            <q-icon name="bookmark" color="teal" />
          </q-item-section>
          <q-item-section>
            <q-item-label>Ödünç Aldıklarım</q-item-label>
            <q-item-label caption>Aktif ve geçmiş ödünçleriniz</q-item-label>
          </q-item-section>
        </q-item>

        <q-item
          v-if="canSeeAllBorrows"
          clickable
          v-ripple
          to="/OdunclerPage"
          active-class="bg-orange-1 text-orange-9 text-weight-bold"
        >
          <q-item-section avatar>
            <q-icon name="swap_horiz" color="orange" />
          </q-item-section>
          <q-item-section>
            <q-item-label>Tüm Ödünçler</q-item-label>
            <q-item-label caption>Tüm personel ödünç takibi</q-item-label>
          </q-item-section>
        </q-item>

        <q-separator class="q-my-md" />

        <q-item-label v-if="isSysAdmin" header class="text-overline text-grey-7">
          YÖNETİM
        </q-item-label>

        <q-item
          v-if="isSysAdmin"
          clickable
          v-ripple
          to="/KullaniciPage"
          active-class="bg-red-1 text-red-10 text-weight-bold"
        >
          <q-item-section avatar>
            <q-icon name="people" color="red-10" />
          </q-item-section>
          <q-item-section>
            <q-item-label>Kullanıcı Yönetimi</q-item-label>
            <q-item-label caption>Personel ve rol yetkileri</q-item-label>
          </q-item-section>
        </q-item>

        <q-item
          v-if="isSysAdmin"
          clickable
          v-ripple
          to="/LogPage"
          active-class="bg-amber-1 text-amber-10 text-weight-bold"
        >
          <q-item-section avatar>
            <q-icon name="history" color="amber-10" />
          </q-item-section>
          <q-item-section>
            <q-item-label>Log Kayıtları</q-item-label>
            <q-item-label caption>İzleme ve Sistem Logları</q-item-label>
          </q-item-section>
        </q-item>
      </q-list>

      <div class="absolute-bottom text-center q-pa-sm text-caption text-grey-6 border-top">
        KGM Kütüphane v1.0
      </div>
    </q-drawer>

    <!-- SAYFA İÇERİĞİ -->
    <q-page-container>
      <q-page class="q-pa-lg">

        <!-- BAŞLIK -->
        <div class="row items-center justify-between q-mb-lg">
          <div>
            <div class="text-h4 text-weight-bold text-primary">
              Kitap Kataloğu
            </div>
            <div class="text-subtitle2 text-grey-7">
              Kütüphanedeki tüm kitapları inceleyin, arama yapın ve yönetin.
            </div>
          </div>

          <div class="row q-gutter-sm">
            <q-btn
              v-if="canManageBooks"
              label="Kitap Ekle"
              color="primary"
              icon="add"
              unelevated
              @click="kitapEkleDialog = true"
            />
          </div>
        </div>

        <!-- KİTAP TABLOSU -->
        <q-card flat bordered class="shadow-1">
          <q-table
            title="Kitap Listesi"
            :rows="kitaplar"
            :columns="columns"
            row-key="id"
            :loading="loading"
            :filter="filter"
            flat
          >
            <template v-slot:top-right>
              <q-input
                outlined
                dense
                debounce="300"
                v-model="filter"
                placeholder="Kitap Ara..."
                style="min-width: 250px"
              >
                <template v-slot:append>
                  <q-icon name="search" />
                </template>
              </q-input>
            </template>

            <template v-slot:body-cell-actions="props">
              <q-td :props="props">
                <q-btn
                  flat
                  round
                  color="info"
                  icon="visibility"
                  @click="kitapDetay(props.row)"
                >
                  <q-tooltip>Detay</q-tooltip>
                </q-btn>

                <q-btn
                  flat
                  round
                  color="positive"
                  icon="book"
                  @click="oduncDialogAc(props.row)"
                >
                  <q-tooltip>Ödünç Al</q-tooltip>
                </q-btn>

                <q-btn
                  v-if="canManageBooks"
                  flat
                  round
                  color="orange"
                  icon="edit"
                  @click="kitapGuncelleFormunuAc(props.row)"
                >
                  <q-tooltip>Düzenle</q-tooltip>
                </q-btn>

                <q-btn
                  v-if="isSysAdmin"
                  flat
                  round
                  color="negative"
                  icon="delete"
                  @click="kitapSil(props.row)"
                >
                  <q-tooltip>Sil</q-tooltip>
                </q-btn>
              </q-td>
            </template>
          </q-table>
        </q-card>

        <!-- KİTAP DETAY DIALOG -->
        <q-dialog v-model="kitapDetayDialog">
          <q-card style="width: 500px; max-width: 90vw">
            <q-card-section class="bg-primary text-white">
              <div class="text-h6">Kitap Detayı</div>
            </q-card-section>

            <q-card-section v-if="secilenKitap" class="q-pt-lg">
              <div class="q-mb-sm"><strong>Kitap Adı:</strong> {{ secilenKitap.kitapAdi }}</div>
              <div class="q-mb-sm"><strong>Yazar:</strong> {{ secilenKitap.yazarAdi }} {{ secilenKitap.yazarSoyadi }}</div>
              <div class="q-mb-sm"><strong>Basım Tarihi:</strong> {{ secilenKitap.basimTarihi ? new Date(secilenKitap.basimTarihi).toLocaleDateString('tr-TR') : '-' }}</div>
              <div class="q-mb-sm"><strong>Raf:</strong> {{ secilenKitap.rafBilgisi || '-' }}</div>
            </q-card-section>

            <q-card-actions align="right" class="q-pa-md">
              <q-btn flat label="Kapat" color="primary" v-close-popup />
            </q-card-actions>
          </q-card>
        </q-dialog>

        <!-- KİTAP EKLE DIALOG -->
        <q-dialog v-model="kitapEkleDialog">
          <q-card style="width: 500px; max-width: 90vw">
            <q-card-section class="bg-primary text-white">
              <div class="text-h6">Yeni Kitap Ekle</div>
            </q-card-section>

            <q-card-section class="q-pt-lg">
              <q-input v-model="yeniKitap.kitapAdi" label="Kitap Adı" outlined class="q-mb-md" />
              <q-input v-model="yeniKitap.yazarAdi" label="Yazar Adı" outlined class="q-mb-md" />
              <q-input v-model="yeniKitap.yazarSoyadi" label="Yazar Soyadı" outlined class="q-mb-md" />
              <q-input v-model="yeniKitap.basimTarihi" label="Basım Tarihi" type="date" outlined class="q-mb-md" />
              <q-input v-model="yeniKitap.rafBilgisi" label="Raf Bilgisi" outlined class="q-mb-md" />
            </q-card-section>

            <q-card-actions align="right" class="q-pa-md">
              <q-btn flat label="İptal" color="negative" v-close-popup />
              <q-btn label="Kaydet" color="primary" unelevated :loading="eklemeLoading" @click="kitapEkle" />
            </q-card-actions>
          </q-card>
        </q-dialog>

        <!-- KİTAP GÜNCELLE DIALOG -->
        <q-dialog v-model="kitapGuncelleDialog">
          <q-card style="width: 500px; max-width: 90vw">
            <q-card-section class="bg-orange text-white">
              <div class="text-h6">Kitap Güncelle</div>
            </q-card-section>

            <q-card-section class="q-pt-lg">
              <q-input v-model="guncellenecekKitap.kitapAdi" label="Kitap Adı" outlined class="q-mb-md" />
              <q-input v-model="guncellenecekKitap.yazarAdi" label="Yazar Adı" outlined class="q-mb-md" />
              <q-input v-model="guncellenecekKitap.yazarSoyadi" label="Yazar Soyadı" outlined class="q-mb-md" />
              <q-input v-model="guncellenecekKitap.basimTarihi" label="Basım Tarihi" type="date" outlined class="q-mb-md" />
              <q-input v-model="guncellenecekKitap.rafBilgisi" label="Raf Bilgisi" outlined class="q-mb-md" />
            </q-card-section>

            <q-card-actions align="right" class="q-pa-md">
              <q-btn flat label="İptal" color="negative" v-close-popup />
              <q-btn label="Güncelle" color="primary" unelevated :loading="guncellemeLoading" @click="kitapGuncelle" />
            </q-card-actions>
          </q-card>
        </q-dialog>

        <!-- ÖDÜNÇ VER DIALOG -->
        <q-dialog v-model="oduncDialog">
          <q-card style="width: 450px; max-width: 90vw">
            <q-card-section class="bg-positive text-white">
              <div class="text-h6">Ödünç Ver</div>
            </q-card-section>

            <q-card-section class="q-pt-lg">
              <div class="q-mb-md text-subtitle1">
                <strong>Kitap:</strong> {{ oduncVerilecekKitap?.kitapAdi }}
              </div>
              <q-input
                v-model="oduncBilgileri.iadeSonTarih"
                label="İade Son Tarihi"
                type="date"
                outlined
                class="q-mb-md"
              />
            </q-card-section>

            <q-card-actions align="right" class="q-pa-md">
              <q-btn flat label="İptal" color="negative" v-close-popup />
              <q-btn label="Ödünç Ver" color="positive" unelevated :loading="oduncLoading" @click="oduncVer" />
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
import { api } from '../boot/axios'
import { useRouter } from 'vue-router'

const $q = useQuasar()
const router = useRouter()
const leftDrawerOpen = ref(true)
const filter = ref('')

function toggleDarkMode() {
  $q.dark.toggle()
  localStorage.setItem('darkMode', $q.dark.isActive ? 'true' : 'false')
}

function cikisYap() {
  localStorage.removeItem('token')
  localStorage.removeItem('kullanici')
  void router.push('/LoginPage')
}

// ==================== KULLANICI ====================

const kullanici = JSON.parse(
  localStorage.getItem('kullanici') || '{}'
)

const isSysAdmin = kullanici.rol === 'SysAdmin'
const isKutuphaneci = kullanici.rol === 'Kutuphaneci'
const canManageBooks = isSysAdmin || isKutuphaneci
const canSeeAllBorrows = isSysAdmin || isKutuphaneci

// ==================== DEĞİŞKENLER ====================

const kitaplar = ref<any[]>([])
const loading = ref(false)
const eklemeLoading = ref(false)
const guncellemeLoading = ref(false)

const kitapEkleDialog = ref(false)
const kitapDetayDialog = ref(false)
const kitapGuncelleDialog = ref(false)
const oduncDialog = ref(false)
const oduncLoading = ref(false)
const oduncVerilecekKitap = ref<any>(null)

const oduncBilgileri = ref({
  kitapId: 0,
  iadeSonTarih: ''
})

const secilenKitap = ref<any>(null)

// ==================== YENİ KİTAP ====================

const yeniKitap = ref({
  kitapAdi: '',
  yazarAdi: '',
  yazarSoyadi: '',
  basimTarihi: '',
  rafBilgisi: ''
})

// ==================== GÜNCELLENECEK KİTAP ====================

const guncellenecekKitap = ref({
  id: 0,
  kitapAdi: '',
  yazarAdi: '',
  yazarSoyadi: '',
  basimTarihi: '',
  kitapDurumID: 1,
  rafBilgisi: ''
})

// ==================== TABLO SÜTUNLARI ====================

const columns = [
  { name: 'kitapAdi', label: 'Kitap Adı', field: 'kitapAdi', align: 'left' as const, sortable: true },
  { name: 'yazarAdi', label: 'Yazar Adı', field: 'yazarAdi', align: 'left' as const, sortable: true },
  { name: 'yazarSoyadi', label: 'Yazar Soyadı', field: 'yazarSoyadi', align: 'left' as const },
  { name: 'basimTarihi', label: 'Basım Tarihi', field: 'basimTarihi', align: 'left' as const },
  { name: 'rafBilgisi', label: 'Raf', field: 'rafBilgisi', align: 'left' as const },
  { name: 'actions', label: 'İşlemler', field: 'actions', align: 'center' as const }
]

// ==================== FONKSİYONLAR ====================

function kitapDetay(kitap: any) {
  secilenKitap.value = kitap
  kitapDetayDialog.value = true
}

function oduncDialogAc(kitap: any) {
  oduncVerilecekKitap.value = kitap
  oduncBilgileri.value = {
    kitapId: kitap.id,
    iadeSonTarih: ''
  }
  oduncDialog.value = true
}

function kitapGuncelleFormunuAc(kitap: any) {
  guncellenecekKitap.value = {
    id: kitap.id,
    kitapAdi: kitap.kitapAdi,
    yazarAdi: kitap.yazarAdi,
    yazarSoyadi: kitap.yazarSoyadi,
    basimTarihi: kitap.basimTarihi?.substring(0, 10) ?? '',
    kitapDurumID: kitap.kitapDurumID ?? 1,
    rafBilgisi: kitap.rafBilgisi ?? ''
  }
  kitapGuncelleDialog.value = true
}

async function kitapGuncelle() {
  guncellemeLoading.value = true
  try {
    await api.put(`/Kitap/${guncellenecekKitap.value.id}`, {
      kitapAdi: guncellenecekKitap.value.kitapAdi,
      yazarAdi: guncellenecekKitap.value.yazarAdi,
      yazarSoyadi: guncellenecekKitap.value.yazarSoyadi,
      basimTarihi: guncellenecekKitap.value.basimTarihi,
      kitapDurumID: guncellenecekKitap.value.kitapDurumID,
      rafBilgisi: guncellenecekKitap.value.rafBilgisi
    })
    kitapGuncelleDialog.value = false
    await kitaplariGetir()
  } catch (error) {
    console.error('Kitap güncellenemedi:', error)
  } finally {
    guncellemeLoading.value = false
  }
}

async function kitapSil(kitap: any) {
  $q.dialog({
    title: 'Silme Onayı',
    message: `"${kitap.kitapAdi}" kitabını silmek istediğinize emin misiniz?`,
    cancel: { label: 'Vazgeç', color: 'grey' },
    ok: { label: 'Sil', color: 'negative' },
    persistent: true
  }).onOk(async () => {
    try {
      await api.delete(`/Kitap/${kitap.id}`)
      $q.notify({ type: 'positive', message: 'Kitap silindi.' })
      await kitaplariGetir()
    } catch (error) {
      console.error('Kitap silinemedi:', error)
      $q.notify({ type: 'negative', message: 'Kitap silinemedi.' })
    }
  })
}

async function oduncVer() {
  if (!oduncBilgileri.value.iadeSonTarih) {
    $q.notify({ type: 'warning', message: 'Lütfen iade son tarihini seçiniz.' })
    return
  }

  oduncLoading.value = true
  try {
    await api.post('/OduncAlma', {
      kitapId: oduncBilgileri.value.kitapId,
      iadeSonTarih: oduncBilgileri.value.iadeSonTarih
    })
    $q.notify({ type: 'positive', message: 'Kitap başarıyla ödünç verildi.' })
    oduncDialog.value = false
    await kitaplariGetir()
  } catch (error: any) {
    console.error('Kitap ödünç verilemedi:', error)
    $q.notify({
      type: 'negative',
      message: error.response?.data || 'Kitap ödünç verilirken bir hata oluştu.'
    })
  } finally {
    oduncLoading.value = false
  }
}

async function kitaplariGetir() {
  loading.value = true
  try {
    const response = await api.get('/Kitap')
    kitaplar.value = response.data
  } catch (error) {
    console.error('Kitaplar alınamadı:', error)
  } finally {
    loading.value = false
  }
}

async function kitapEkle() {
  eklemeLoading.value = true
  try {
    await api.post('/Kitap', yeniKitap.value)
    kitapEkleDialog.value = false
    yeniKitap.value = { kitapAdi: '', yazarAdi: '', yazarSoyadi: '', basimTarihi: '', rafBilgisi: '' }
    await kitaplariGetir()
  } catch (error) {
    console.error('Kitap eklenemedi:', error)
  } finally {
    eklemeLoading.value = false
  }
}

// ==================== SAYFA AÇILINCA ====================

onMounted(() => {
  if (localStorage.getItem('darkMode') === 'true') {
    $q.dark.set(true)
  }
  kitaplariGetir()
})
</script>
